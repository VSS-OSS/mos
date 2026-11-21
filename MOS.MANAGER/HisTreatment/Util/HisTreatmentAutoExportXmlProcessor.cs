using AutoMapper;
using His.Bhyt.ExportXml;
using His.Bhyt.ExportXml.Base;
using Inventec.Common.Logging;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisIcd;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Core;
using MOS.ApiConsumerManager;
using MOS.LibraryMessage;
using MOS.MANAGER.HisTreatment.Xml;

namespace MOS.MANAGER.HisTreatment.Util
{
    public enum xmlCheckinResultOption
    {
        /// <summary>
        /// tạo thành công và lưu thành công file vào FSS
        /// </summary>
        success = 1,

        /// <summary>
        /// tạo thất bại, tạo thành công nhưng lưu file vào FSS thất bại
        /// </summary>
        failsed = 2,

        /// <summary>
        /// gửi thành công
        /// </summary>
        sendSuccess = 3,

        /// <summary>
        /// gửi thất bại
        /// </summary>
        sendFailse = 4,
    }

    /// <summary>
    /// Cấu hình HSM parse từ key MOS.CHECK_IN.HSM.IS_USE_HSM
    /// Format: HsmType|UserCode|Password|SecretKey|CCCD|SerialNumber
    /// </summary>
    class HsmConfigADO
    {
        public long HsmType { get; set; }
        public string HsmUserCode { get; set; }
        public string Password { get; set; }
        public string SecretKey { get; set; }
        public string IdentityNumber { get; set; }
        public string HsmSerialNumber { get; set; }

        public static HsmConfigADO Parse(string configValue)
        {
            if (string.IsNullOrWhiteSpace(configValue))
                return null;

            string[] parts = configValue.Split('|');
            if (parts.Length < 6)
            {
                LogSystem.Warn("Cau hinh MOS.CHECK_IN.HSM.IS_USE_HSM khong hop le, can it nhat 6 phan tu. Gia tri: " + configValue);
                return null;
            }

            long hsmType;
            if (!long.TryParse(parts[0], out hsmType) || hsmType <= 0)
            {
                LogSystem.Warn("HsmType khong hop le: " + parts[0]);
                return null;
            }

            if (string.IsNullOrWhiteSpace(parts[5]))
            {
                LogSystem.Warn("HsmSerialNumber (serial chung thu) khong duoc de trong");
                return null;
            }

            return new HsmConfigADO
            {
                HsmType = hsmType,
                HsmUserCode = parts[1],
                Password = parts[2],
                SecretKey = parts[3],
                IdentityNumber = parts[4],
                HsmSerialNumber = parts[5]
            };
        }
    }

    class HisTreatmentAutoExportXmlProcessor : BusinessBase
    {
        /// <summary>vCong 62522: do dai (byte) cot XML_CHECKIN_DESC (VARCHAR2(500))</summary>
        private const int XML_CHECKIN_DESC_MAX_BYTES = 500;

        /// <summary>
        /// Bytes ban tin check-in vua dung trong lan goi Run() gan nhat (da ky HSM neu vien bat ky).
        /// null khi lan goi do KHONG dung ban tin (ho so cap cuu, da sinh truoc do, chua bat cau hinh
        /// xuat XML check-in cua luong cong giam dinh...).
        /// Muc dich: caller (luong dong bo Trung tam dieu hanh y te) dung LAI dung ban tin nay thay vi
        /// dung lai lan hai -> khong ton them va khong the lech noi dung giua 2 cong.
        /// </summary>
        public byte[] LastCheckInBytes { get; private set; }

        public void Run(HIS_TREATMENT treatment, HIS_BRANCH branch, HIS_PATIENT_TYPE_ALTER pta, HIS_SERVICE_REQ exam)
        {
            try
            {
                if (treatment.IS_EMERGENCY != 1 && treatment.XML_CHECKIN_URL == null && HisTreatmentCFG.AUTO_EXPORT_XML_CHECK_IN && !string.IsNullOrWhiteSpace(HisTreatmentCFG.XML_CHECK_IN_FOLDER_PATH) && treatment.TDL_PATIENT_TYPE_ID.HasValue && IsNotNullOrEmpty(HisTreatmentCFG.XML_CHECK_IN__PATIENT_TYPE_IDs) && HisTreatmentCFG.XML_CHECK_IN__PATIENT_TYPE_IDs.Contains(treatment.TDL_PATIENT_TYPE_ID.Value))
                {
                    string fileStoreLocation = Path.Combine(HisTreatmentCFG.XML_CHECK_IN_FOLDER_PATH, branch.HEIN_MEDI_ORG_CODE);
                    InputADO inputADO = new InputADO();
                    inputADO.Treatment = new HisTreatmentGet().GetView3ById(treatment.ID);
                    inputADO.Branch = branch;
                    inputADO.ExamServiceReq = exam;
                    inputADO.TotalIcdData = new HisIcdGet().Get(new HisIcdFilterQuery());
                    inputADO.ListSereServ = new HisSereServGet().GetView2ByTreatmentId(treatment.ID);
                    inputADO.ListHeinMediOrg = HisMediOrgCFG.GetDataContainingCode(pta?.HEIN_MEDI_ORG_CODE);
                    Mapper.CreateMap<HIS_PATIENT_TYPE_ALTER, V_HIS_PATIENT_TYPE_ALTER>();
                    inputADO.PatientTypeAlter = Mapper.Map<V_HIS_PATIENT_TYPE_ALTER>(pta);
                    CreateXmlMain createXmlMain = new CreateXmlMain(inputADO);
                    string fileName = "";
                    string messageError = "";
                    MemoryStream memoryStream = createXmlMain.RunQd130CheckInPlus(ref messageError, ref fileName);
                    byte[] array = memoryStream?.ToArray();
                    string format = "UPDATE HIS_TREATMENT SET XML_CHECKIN_URL = :{0}, XML_CHECKIN_DESC = :{1}, XML_CHECKIN_RESULT = :{2} WHERE ID = :{3}";
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string text = "";
                    if (memoryStream == null)
                    {
                        LogSystem.Error("Tu dong xuat XML check in that bai");
                        text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, messageError), SqlBind.AddP(dictionary, (short)2), SqlBind.AddP(dictionary, treatment.ID));
                    }
                    else
                    {
                        byte[] array2 = array;
                        if (array != null && !string.IsNullOrWhiteSpace(HisTreatmentCFG.HSM_IS_USE_HSM))
                        {
                            HsmConfigADO hsmConfigADO = HsmConfigADO.Parse(HisTreatmentCFG.HSM_IS_USE_HSM);
                            if (hsmConfigADO != null)
                            {
                                byte[] array3 = SignXmlByHsm(array, hsmConfigADO, treatment.TREATMENT_CODE);
                                if (array3 != null)
                                {
                                    array2 = array3;
                                    LogSystem.Info("Ky HSM XML checkin thanh cong truoc khi upload FSS: " + treatment.TREATMENT_CODE);
                                }
                                else
                                {
                                    LogSystem.Warn("Ky HSM XML checkin that bai, upload XML chua ky: " + treatment.TREATMENT_CODE);
                                }
                            }
                        }
                        LastCheckInBytes = array2;
                        FileUploadInfo fileUploadInfo = null;
                        Exception ex = null;
                        try
                        {
                            using (MemoryStream stream = new MemoryStream(array2))
                            {
                                fileUploadInfo = FileUpload.UploadFile("MOS", fileStoreLocation, stream, fileName, keepOriginalFile: true);
                            }
                        }
                        catch (Exception ex2)
                        {
                            LogSystem.Error(ex2);
                            ex = ex2;
                        }
                        if (fileUploadInfo == null)
                        {
                            LogSystem.Error("Tai file XML check in len he thong FSS that bai");
                            string message = MessageUtil.GetMessage(Message.Enum.HisTreatment_UploadXml4210ThatBai, base.param.LanguageCode);
                            string value = IntegrationErrorMessage.ToShort((ex != null) ? IntegrationErrorMessage.FromException(ex, IntegrationPartner.FileStorage, null, message) : IntegrationErrorMessage.Build(ErrorSource.Connection, IntegrationPartner.FileStorage, message, "Máy chủ lưu trữ file không trả về thông tin file đã lưu"), 500);
                            text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, value), SqlBind.AddP(dictionary, (short)2), SqlBind.AddP(dictionary, treatment.ID));
                        }
                        else
                        {
                            text = string.Format(format, SqlBind.AddP(dictionary, fileUploadInfo.Url), SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, (short)1), SqlBind.AddP(dictionary, treatment.ID));
                            LogSystem.Info("Xuất XML checkin ho so dieu tri: " + treatment.TREATMENT_CODE + " thanh cong");
                        }
                    }
                    if (!DAOWorker.SqlDAO.Execute(text, dictionary))
                    {
                        LogSystem.Error("Cap nhat XML_CHECKIN_URL, XML_CHECKIN_DESC, XML_CHECKIN_RESULT cho HIS_TREATMENT that bai");
                    }
                }
                else
                {
                    LogSystem.Error("Xuất xml check-in thất bại, kiểm tra điều kiện lại thỏa mãn để xuất xml check-in");
                }
            }
            catch (Exception ex3)
            {
                LogSystem.Error(ex3);
            }
        }

        private void SendCheckInToGateway(HIS_TREATMENT treatment, HIS_BRANCH branch, byte[] xmlBytes)
        {
            try
            {
                string connect_infor = HisQD130BytCFG.ConnectionInfoQd130Byt(branch.ID);
                if (string.IsNullOrEmpty(connect_infor))
                {
                    LogSystem.Warn("Khong co cau hinh HIS.QD_130_BYT.CONNECTION_INFO, bo qua gui check-in len cong giam dinh");
                    return;
                }

                List<string> connectInfors = connect_infor.Split('|').ToList();
                if (connectInfors.Count < 3 || string.IsNullOrEmpty(connectInfors[0]) || string.IsNullOrEmpty(connectInfors[1]) || string.IsNullOrEmpty(connectInfors[2]))
                {
                    LogSystem.Warn("Cau hinh HIS.QD_130_BYT.CONNECTION_INFO khong hop le");
                    return;
                }

                string address = connectInfors[0];
                string username = connectInfors[1];
                string password = connectInfors[2];
                string checkinApi = null;
                if (connectInfors.Count > 6 && !string.IsNullOrEmpty(connectInfors[6]))
                {
                    checkinApi = connectInfors[6];
                }

                // Ký HSM trước khi gửi (tương tự FE gọi api/EmrSign/SignXmlBhyt)
                byte[] xmlBytesToSend = xmlBytes;
                HsmConfigADO hsmConfig = HsmConfigADO.Parse(HisTreatmentCFG.HSM_IS_USE_HSM);
                if (hsmConfig != null)
                {
                    byte[] signedBytes = SignXmlByHsm(xmlBytes, hsmConfig, treatment.TREATMENT_CODE);
                    if (signedBytes != null)
                    {
                        xmlBytesToSend = signedBytes;
                        LogSystem.Info("Ky HSM XML checkin thanh cong: " + treatment.TREATMENT_CODE);
                    }
                    else
                    {
                        LogSystem.Warn("Ky HSM XML checkin that bai, gui XML chua ky: " + treatment.TREATMENT_CODE);
                    }
                }

                string checkInData = Convert.ToBase64String(xmlBytesToSend);

                InputADO ado = new InputADO();
                ado.Branch = branch;
                ado.ListHeinMediOrg = HisMediOrgCFG.DATA;
                ado.serverInfo = new ServerInfo();
                ado.serverInfo.Username = username;
                ado.serverInfo.Password = password;
                ado.serverInfo.Address = address;
                ado.serverInfo.checkinApi = checkinApi;
                ado.checkInData = checkInData;

                CreateXmlMain xmlCreator = new CreateXmlMain(ado);
                SyncResultADO syncResultADO = xmlCreator.SendXmlCheckIn().Result;

                string sql = "UPDATE HIS_TREATMENT SET XML_CHECKIN_DESC = :{0}, XML_CHECKIN_RESULT = :{1} WHERE ID = :{2}";
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "";
                if (syncResultADO != null)
                {
                    if (!syncResultADO.Success)
                    {
                        LogSystem.Error("Tu dong gui XML checkin len cong giam dinh that bai: " + syncResultADO.Message);
                        //vCong 62522: mo ta loi da phan loai nguon (cau hinh / ket noi / tai khoan / cong BHXH tra loi)
                        query = String.Format(sql, SqlBind.AddP(sqlParams, MOS.MANAGER.HisTreatment.Xml.ExportXml.DescribeSyncError(syncResultADO, MOS.MANAGER.HisTreatment.Xml.ExportXml.HEADLINE_SEND_CHECKIN, XML_CHECKIN_DESC_MAX_BYTES)), SqlBind.AddP(sqlParams, (short?)xmlCheckinResultOption.sendFailse), SqlBind.AddP(sqlParams, treatment.ID));
                    }
                    else
                    {
                        query = String.Format(sql, SqlBind.AddP(sqlParams, ""), SqlBind.AddP(sqlParams, (short?)xmlCheckinResultOption.sendSuccess), SqlBind.AddP(sqlParams, treatment.ID));
                        LogSystem.Info("Tu dong gui XML checkin len cong giam dinh thanh cong: " + treatment.TREATMENT_CODE);
                    }
                }

                if (!string.IsNullOrEmpty(query) && !DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    LogSystem.Error("Cap nhat XML_CHECKIN_DESC, XML_CHECKIN_RESULT sau khi gui check-in that bai");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Tu dong gui XML checkin len cong giam dinh that bai");
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gọi thẳng API EMR api/EmrSign/SignXmlBhyt bằng HttpClient để ký HSM file XML
        /// Tương tự FE gọi SourceFileSignApi() trong UCExportXml.cs
        /// EMR API URL lấy từ AppSettings key "Inventec.EmrConsumer.Emr.Uri"
        /// </summary>
        private byte[] SignXmlByHsm(byte[] xmlBytes, HsmConfigADO hsmConfig, string treatmentCode)
        {
            try
            {
                LogSystem.Info("SignXmlByHsm__1. Begin. treatmentCode: " + treatmentCode);
                string xmlBase64 = Convert.ToBase64String(xmlBytes);
                LogSystem.Info("SignXmlByHsm__2. xmlBase64.Length: " + xmlBase64.Length + ", HsmType: " + hsmConfig.HsmType + ", HsmUserCode: " + hsmConfig.HsmUserCode + ", HsmSerialNumber: " + hsmConfig.HsmSerialNumber);

                var signData = new
                {
                    XmlBase64 = xmlBase64,
                    TagStoreSignatureValue = "CHUKYDONVI",
                    ConfigData = new
                    {
                        HsmType = hsmConfig.HsmType,
                        HsmUserCode = hsmConfig.HsmUserCode,
                        Password = hsmConfig.Password,
                        SecretKey = hsmConfig.SecretKey,
                        IdentityNumber = hsmConfig.IdentityNumber,
                        HsmSerialNumber = hsmConfig.HsmSerialNumber
                    }
                };

                Inventec.Core.CommonParam paramSign = new Inventec.Core.CommonParam();
                LogSystem.Info("SignXmlByHsm__3. Goi EmrConsumerWrapper.Post api/EmrSign/SignXmlBhyt");

                string signedXmlBase64 = ApiConsumerManager.ApiConsumerStore.EmrConsumerWrapper.Post<string>(true,"api/EmrSign/SignXmlBhyt",paramSign,signData);

                LogSystem.Info("SignXmlByHsm__4. signedXmlBase64 is null: " + (signedXmlBase64 == null + ", isEmpty: " + string.IsNullOrEmpty(signedXmlBase64)));

                if (paramSign.HasException || (paramSign.Messages != null && paramSign.Messages.Count > 0))
                {
                    string msgs = paramSign.Messages != null ? string.Join("; ", paramSign.Messages) : "";
                    LogSystem.Warn("SignXmlByHsm__4.WARN. paramSign.Messages: " + msgs);
                }

                if (string.IsNullOrEmpty(signedXmlBase64))
                {
                    LogSystem.Warn("SignXmlByHsm__4.FAIL. Ket qua ky rong cho ho so: " + treatmentCode);
                    return null;
                }

                byte[] signedBytes = Convert.FromBase64String(signedXmlBase64);
                LogSystem.Info("SignXmlByHsm__5. THANH CONG. signedBytes.Length: " + signedBytes.Length + " | treatmentCode: " + treatmentCode);
                return signedBytes;
            }
            catch (Exception ex)
            {
                LogSystem.Error("SignXmlByHsm EXCEPTION cho ho so: " + treatmentCode);
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
