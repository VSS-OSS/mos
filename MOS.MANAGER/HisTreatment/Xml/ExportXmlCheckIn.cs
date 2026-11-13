
using His.Bhyt.ExportXml;
using His.Bhyt.ExportXml.Base;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment.Util;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Xml
{
    public class ExportXmlCheckIn : BusinessBase
    {
        public async Task<bool> XmlCheckIn(HIS_TREATMENT treatment)
        {
            bool result = false;
            //vCong 62522: doi tac dang goi khi phat sinh exception (FSS khi tai file, cong BHXH khi gui) de ghi dung nguon loi
            IntegrationPartner stagePartner = null;
            string stageHeadline = null;
            try
            {
                if (treatment != null && !string.IsNullOrWhiteSpace(treatment.XML_CHECKIN_URL)
                    && treatment.TDL_PATIENT_TYPE_ID.HasValue
                    && IsNotNullOrEmpty(HisTreatmentCFG.XML_CHECK_IN__PATIENT_TYPE_IDs)
                    && HisTreatmentCFG.XML_CHECK_IN__PATIENT_TYPE_IDs.Contains(treatment.TDL_PATIENT_TYPE_ID.Value))
                {
                    stagePartner = IntegrationPartner.FileStorage;
                    stageHeadline = "Tải file XML check-in từ máy chủ lưu trữ để gửi cổng giám định BHXH thất bại";
                    System.IO.MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(treatment.XML_CHECKIN_URL);
                    stagePartner = null;
                    if (stream != null)
                    {
                        HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
                        string connect_infor = HisQD130BytCFG.ConnectionInfoQd130Byt(branch.ID);
                        string username = null, password = null, address = null, checkinApi = null;
                        List<string> connectInfors = new List<string>();
                        string logMessage = ExportXml.DescribeConfigMissing();
                        if (string.IsNullOrEmpty(connect_infor))
                        {
                            LogSystem.Warn("Lỗi cấu hình hệ thống HIS.QD_130_BYT.CONNECTION_INFO");

                            if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML_CHECKIN_RESULT = :param1, XML_CHECKIN_DESC = :param2 WHERE ID = :param3", (short?)xmlCheckinResultOption.sendFailse, logMessage, treatment.ID))
                            {
                                throw new Exception("Update HisTreatment that bai");
                            }
                            return false;
                        }
                        else
                        {
                            connectInfors = connect_infor.Split('|').ToList();
                            if (connectInfors.Count < 3 || string.IsNullOrEmpty(connectInfors[0]) || string.IsNullOrEmpty(connectInfors[1]) || string.IsNullOrEmpty(connectInfors[2]))
                            {
                                LogSystem.Warn("Lỗi cấu hình hệ thống HIS.QD_130_BYT.CONNECTION_INFO");
                                if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML_CHECKIN_RESULT = :param1, XML_CHECKIN_DESC = :param2 WHERE ID = :param3", (short?)xmlCheckinResultOption.sendFailse, logMessage, treatment.ID))
                                {
                                    throw new Exception("Update HisTreatment that bai");
                                }
                                return false;
                            }
                        }
                        address = connectInfors[0];
                        username = connectInfors[1];
                        password = connectInfors[2];
                        if (connectInfors.Count > 6 && !string.IsNullOrEmpty(connectInfors[6]))
                        {
                            checkinApi = connectInfors[6];
                        }

                        // Convert byte[] to Base64 String
                        stream.Seek(0, SeekOrigin.Begin); // Đặt con trỏ về đầu của MemoryStream
                        string checkInData = Convert.ToBase64String(stream.ToArray());

                        His.Bhyt.ExportXml.Base.InputADO ado = new His.Bhyt.ExportXml.Base.InputADO();
                        ado.Branch = branch;
                        ado.ListHeinMediOrg = HisMediOrgCFG.DATA;
                        ado.serverInfo = new ServerInfo();
                        ado.serverInfo.Username = username;
                        ado.serverInfo.Password = password;
                        ado.serverInfo.Address = address;
                        ado.serverInfo.checkinApi = checkinApi;
                        ado.checkInData = checkInData;

                        CreateXmlMain xmlCreator = new CreateXmlMain(ado);
                        stagePartner = ExportXml.BHXH_PARTNER;
                        stageHeadline = ExportXml.HEADLINE_SEND_CHECKIN;
                        SyncResultADO syncResultADO = await xmlCreator.SendXmlCheckIn();
                        stagePartner = null;

                        string sql = "UPDATE HIS_TREATMENT SET XML_CHECKIN_DESC = :{0}, XML_CHECKIN_RESULT = :{1} WHERE ID = :{2}";
                        Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                        string query = "";
                        if (syncResultADO != null)
                        {
                            if (!syncResultADO.Success)
                            {
                                LogSystem.Error("Xuất XML checkin that bai");
                                //vCong 62522: ghi mo ta loi da phan loai nguon (cau hinh / ket noi / tai khoan / cong BHXH tra loi) thay cho cau chung cua thu vien
                                query = String.Format(sql, SqlBind.AddP(sqlParams, ExportXml.DescribeSyncError(syncResultADO, ExportXml.HEADLINE_SEND_CHECKIN, ExportXml.XML_DESC_MAX_BYTES)), SqlBind.AddP(sqlParams, (short?)xmlCheckinResultOption.sendFailse), SqlBind.AddP(sqlParams, treatment.ID));
                            }
                            else
                            {
                                query = String.Format(sql, SqlBind.AddP(sqlParams, null), SqlBind.AddP(sqlParams, (short?)xmlCheckinResultOption.sendSuccess), SqlBind.AddP(sqlParams, treatment.ID));
                                LogSystem.Info("Xuất XML checkin ho so dieu tri: " + treatment.TREATMENT_CODE + " thanh cong");
                                result = true;
                            }
                        }
                        if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                        {
                            throw new Exception("Cap nhat XML_CHECKIN_URL, XML_CHECKIN_DESC, XML_CHECKIN_RESULT cho HIS_TREATMENT that bai");
                        }
                    }
                    else
                    {
                        LogSystem.Error("Tai file XML check in theo duong dan XML_CHECKIN_URL that bai");
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML_CHECKIN_RESULT = :param1, XML_CHECKIN_DESC = :param2, XML_CHECKIN_URL = NULL WHERE ID = :param3", (short?)xmlCheckinResultOption.failsed, MOS.MANAGER.Base.MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTreatment_UploadXmlCheckInThatBai, param.LanguageCode), treatment.ID))
                        {
                            throw new Exception("Update HisTreatment that bai");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("Tai file XML check in theo duong dan XML_CHECKIN_URL that bai");
                string errorDesc = MOS.MANAGER.Base.MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTreatment_UploadXmlCheckInThatBai, param.LanguageCode);
                if (stagePartner != null)
                {
                    //vCong 62522: loi khi tai file tu FSS / goi cong BHXH -> ghi nguon loi (ket noi, phia doi tac, may chu HIS...)
                    errorDesc = IntegrationErrorMessage.ToShort(IntegrationErrorMessage.FromException(ex, stagePartner, null, stageHeadline), ExportXml.XML_DESC_MAX_BYTES);
                }
                if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML_CHECKIN_RESULT = :param1, XML_CHECKIN_DESC = :param2, XML_CHECKIN_URL = NULL WHERE ID = :param3", (short?)xmlCheckinResultOption.failsed, errorDesc, treatment.ID))
                {
                    throw new Exception("Update HisTreatment that bai");
                }
                return false;
            }
            return result;
        }
    }
}
