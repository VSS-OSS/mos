using Inventec.Core;
using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisTracking;
using MOS.MANAGER.HisSereServPttt;
using MOS.MANAGER.HisHeinApproval;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisServiceReq;
using MOS.UTILITY;
using MOS.MANAGER.HisDebate;
using His.Bhyt.ExportXml;
using Inventec.Fss.Utility;
using Inventec.Fss.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisTreatment.Util;
using His.Bhyt.ExportXml.Base;
using System.Net.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using Newtonsoft.Json;
using MOS.MANAGER.Base.IntegrationError;
using His.ExportXml;
using His.ExportXml.Base;
using Inventec.Common.DateTime;
using MOS.LibraryMessage;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace MOS.MANAGER.HisTreatment.Xml
{
    public class ExportXml : BusinessBase
    {
        #region vCong 62522: phan loai nguon loi ghi vao cot XML2076_DESC / XML_CHECKIN_DESC

        internal static readonly IntegrationPartner BHXH_PARTNER = IntegrationPartner.Bhxh;

        /// <summary>Do dai (byte) cot XML2076_DESC, XML_CHECKIN_DESC (VARCHAR2(500))</summary>
        internal const int XML_DESC_MAX_BYTES = 500;

        internal const string HEADLINE_SEND_2076 = "Gửi hồ sơ XML 2076 lên cổng giám định BHXH thất bại";
        internal const string HEADLINE_SEND_CHECKIN = "Gửi XML check-in lên cổng giám định BHXH thất bại";

        /// <summary>Thieu/sai khoa cau hinh ket noi cong giam dinh (HIS.QD_130_BYT.CONNECTION_INFO) - ban rut gon cho cot *_DESC</summary>
        internal static string DescribeConfigMissing()
        {
            return IntegrationErrorMessage.ToShort(IntegrationErrorMessage.ConfigError(BHXH_PARTNER,
                "Chưa cấu hình hoặc cấu hình sai kết nối cổng giám định BHXH (HIS.QD_130_BYT.CONNECTION_INFO: địa chỉ|tài khoản|mật khẩu)"), XML_DESC_MAX_BYTES);
        }

        /// <summary>
        /// Mo ta loi tu ket qua gui ho so cua thu vien His.Bhyt.ExportXml theo SyncResultADO.ErrorCode
        /// (01 cau hinh, 02 ket noi, 03 tai khoan, 04 tao du lieu XML, 05 cong tra loi, 06 goi API gui ho so loi, 99 phan hoi khong doc duoc)
        /// -> ban rut gon (cat theo byte) cho cot mo ta loi.
        /// </summary>
        internal static string DescribeSyncError(SyncResultADO syncResult, string headline, int maxBytes)
        {
            string raw = syncResult != null ? syncResult.Message : null;
            string code = syncResult != null && syncResult.ErrorCode != null ? syncResult.ErrorCode.Trim() : null;
            string built;
            try
            {
                switch (code)
                {
                    case "01":
                        built = IntegrationErrorMessage.Build(ErrorSource.Config, BHXH_PARTNER, headline + ": thiếu/sai cấu hình kết nối (HIS.QD_130_BYT.CONNECTION_INFO)", raw);
                        break;
                    case "02":
                        built = IntegrationErrorMessage.Build(ErrorSource.Connection, BHXH_PARTNER, headline + ": không kết nối được tới cổng giám định BHXH", raw);
                        break;
                    case "03":
                        built = IntegrationErrorMessage.Build(ErrorSource.Config, BHXH_PARTNER, headline + ": đăng nhập cổng thất bại, kiểm tra tài khoản/mật khẩu trong HIS.QD_130_BYT.CONNECTION_INFO", raw);
                        break;
                    case "04":
                        built = IntegrationErrorMessage.Build(ErrorSource.Business, BHXH_PARTNER, headline + ": không tạo được dữ liệu XML của hồ sơ", raw);
                        break;
                    case "05":
                    case "06":
                    case "99":
                        built = IntegrationErrorMessage.PartnerError(BHXH_PARTNER, raw, headline);
                        break;
                    default:
                        built = String.IsNullOrWhiteSpace(raw)
                            ? IntegrationErrorMessage.NoResponse(BHXH_PARTNER, "gửi hồ sơ")
                            : IntegrationErrorMessage.Build(IntegrationErrorClassifier.ClassifyByMessage(raw), BHXH_PARTNER, headline, raw);
                        break;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return raw;
            }
            LogSystem.Warn("Gui XML len cong giam dinh (vCong62522): " + built);
            return IntegrationErrorMessage.ToShort(built, maxBytes);
        }

        #endregion

        private static bool IS_SET_XML_CONFIG = false;
        private Dictionary<string, LoginResultLDO> dicLoginResultByUserName = new Dictionary<string, LoginResultLDO>();
        private LoginResultLDO plv = null;

        public bool ExportXML4210(long treatmentId, long branchId)
        {
            bool result = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(HisHeinApprovalCFG.XML4210_FOLDER_PATH))
                {
                    HisHeinApprovalViewFilterQuery filter = new HisHeinApprovalViewFilterQuery();
                    filter.TREATMENT_ID = treatmentId;
                    List<V_HIS_HEIN_APPROVAL> heinApprovals = new HisHeinApprovalGet().GetView(filter);

                    HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == branchId);
                    string folderPath = string.Format("{0}\\{1}", HisHeinApprovalCFG.XML4210_FOLDER_PATH, branch.HEIN_MEDI_ORG_CODE);

                    heinApprovals = heinApprovals != null ? heinApprovals.Where(o => HisHeinApprovalCFG.HEIN_CARD_NUMBER_PREFIX_RESTRICTS == null || !HisHeinApprovalCFG.HEIN_CARD_NUMBER_PREFIX_RESTRICTS.Any(a => !string.IsNullOrWhiteSpace(a) && o.HEIN_CARD_NUMBER.StartsWith(a))).ToList() : null;

                    if (!IsNotNullOrEmpty(heinApprovals))
                    {
                        LogSystem.Warn("Ko ton tai du lieu duyet BHYT nao cho phep xuat tu dong");
                        return false;
                    }
                    List<long> heinApprovalIds = heinApprovals.Select(s => s.ID).ToList();

                    His.Bhyt.ExportXml.Base.InputADO ado = new His.Bhyt.ExportXml.Base.InputADO();
                    ado.HeinApprovals = heinApprovals;
                    ado.ListSereServ = new HisSereServGet().GetView2ByHeinApprovalIds(heinApprovalIds);
                    ado.Treatment = new HisTreatmentGet().GetView3ById(treatmentId);

                    List<HIS_DHST> dhsts = new HisDhstGet().GetByTreatmentId(treatmentId);
                    ado.Dhst = IsNotNullOrEmpty(dhsts) ? dhsts.OrderByDescending(o => o.ID).FirstOrDefault(o => o.WEIGHT.HasValue) ?? dhsts.OrderByDescending(o => o.ID).FirstOrDefault() : null;
                    ado.Branch = branch;
                    ado.SereServTeins = new HisSereServTeinGet().GetViewByTreatmentId(treatmentId);
                    ado.Trackings = new HisTrackingGet().GetByTreatmentId(treatmentId);
                    ado.SereServPttts = new HisSereServPtttGet().GetViewByTreatmentId(treatmentId);
                    ado.BedLogs = new HisBedLogGet().GetViewByTreatmentId(treatmentId);
                    ado.ListDebate = new HisDebateGet().GetByTreatmentId(treatmentId);
                    ado.ListDhsts = dhsts;
                    List<long> ekipIds = ado.ListSereServ != null ? ado.ListSereServ.Where(o => o.EKIP_ID.HasValue).Select(s => s.EKIP_ID.Value).ToList() : null;
                    if (IsNotNullOrEmpty(ekipIds))
                    {
                        ado.EkipUsers = new HisEkipUserGet().GetByEkipIds(ekipIds);
                    }

                    bool noConstraintRoomWithMaterialPackage = HisHeinBhytCFG.CALC_MATERIAL_PACKAGE_PRICE_OPTION == HisHeinBhytCFG.CalcMaterialPackagePriceOption.NO_CONSTRAINT_ROOM;

                    ado.MaterialPackageOption = noConstraintRoomWithMaterialPackage ? "1" : null;
                    ado.MaterialPriceOriginalOption = HisHeinBhytCFG.XML__4210__MATERIAL_PRICE_OPTION;
                    ado.MaterialStentRatio = HisHeinBhytCFG.XML__4210__MATERIAL_STENT_RATIO_OPTION;
                    ado.TenBenhOption = HisHeinBhytCFG.XML_EXPORT__TEN_BENH_OPTION;
                    ado.MaterialTypes = HisMaterialTypeCFG.DATA;
                    ado.HeinServiceTypeCodeNoTutorial = HisHeinBhytCFG.XML_EXPORT__HEIN_CODE_NO_TUTORIAL;
                    ado.XMLNumbers = HisHeinBhytCFG.XML_EXPORT__NUMBER;
                    ado.MaterialStent2Limit = HisHeinBhytCFG.XML_EXPORT__MATERIAL_STENT2_LIMIT_OPTION;
                    ado.IsTreatmentDayCount6556 = HisHeinBhytCFG.IS_TREATMENT_DAY_COUNT_6556;
                    ado.ListHeinMediOrg = HisMediOrgCFG.DATA;
                    ado.MaBacSiOption = HisHeinBhytCFG.MA_BAC_SI_EXAM_OPTION;
                    ado.ConfigData = Loader.CONFIGs;
                    ado.TotalIcdData = HisIcdCFG.DATA;
                    ado.TotalSericeData = HisServiceCFG.DATA_VIEW;
                    ado.ListHeinServiceType = HisHeinServiceTypeCFG.DATA;
                    this.SetXmlCreatorConfig();
                    His.Bhyt.ExportXml.CreateXmlMain xmlCreator = new His.Bhyt.ExportXml.CreateXmlMain(ado);
                    string messageError = "";
                    MemoryStream memoryStream = xmlCreator.Run4210Plus(ref messageError);
                    //Neu cau hinh khong xuat XML voi cac ho so ko co cong kham va ho so ko co cong kham thi ket thuc
                    if (!HisHeinApprovalCFG.NOT_AUTO_EXPORT_XML_NO_EXAM
                        || ado.ListSereServ.Exists(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH && o.IS_NO_EXECUTE == null && o.IS_EXPEND == null))
                    {
                        result = this.ProcessExport4210Bhyt(treatmentId, branch, memoryStream, heinApprovals[0].TREATMENT_CODE, heinApprovals[0].TDL_PATIENT_CODE, ref messageError);
                    }

                }
                else
                {
                    LogSystem.Error("Thu muc luu file XML4210 tren server chua duoc cau hinh");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
            return result;
        }

        private bool ProcessExport4210Bhyt(long treatmentId, HIS_BRANCH branch, MemoryStream memoryStream, string treatmentCode, string patientCode, ref string messageError)
        {
            bool result = false;
            try
            {
                string format = "UPDATE HIS_TREATMENT SET XML4210_URL = :{0}, XML4210_RESULT = :{1}, XML4210_DESC= :{2} WHERE ID = :{3}";
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string text = "";
                if (memoryStream == null)
                {
                    LogSystem.Error("Xuat xml4210 ho so dieu tri: " + treatmentCode + " that bai");
                    text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, 2L), SqlBind.AddP(dictionary, messageError), SqlBind.AddP(dictionary, treatmentId));
                }
                else
                {
                    string fileName = $"{Inventec.Common.DateTime.Get.Now().Value}___{treatmentCode}___{patientCode}.xml";
                    FileUploadInfo fileUploadInfo = null;
                    try
                    {
                        string fileStoreLocation = $"{HisHeinApprovalCFG.XML4210_FOLDER_PATH}\\{branch.HEIN_MEDI_ORG_CODE}";
                        fileUploadInfo = FileUpload.UploadFile("MOS", fileStoreLocation, memoryStream, fileName, keepOriginalFile: true);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                    if (fileUploadInfo == null)
                    {
                        LogSystem.Error("Tai file XML4210 ho so dieu tri: " + treatmentCode + " len he thong FSS that bai");
                        text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, 2L), SqlBind.AddP(dictionary, MessageUtil.GetMessage(Message.Enum.HisTreatment_UploadXml4210ThatBai, base.param.LanguageCode)), SqlBind.AddP(dictionary, treatmentId));
                    }
                    else
                    {
                        text = string.Format(format, SqlBind.AddP(dictionary, fileUploadInfo.Url), SqlBind.AddP(dictionary, 1L), SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, treatmentId));
                        LogSystem.Info("Xuat xml4210 ho so dieu tri: " + treatmentCode + " thanh cong");
                        result = true;
                    }
                }
                if (!DAOWorker.SqlDAO.Execute(text, dictionary))
                {
                    LogSystem.Error("Cap nhat XML4210 URL cho ho so dieu tri: " + treatmentCode + " that bai");
                }
            }
            catch (Exception ex2)
            {
                LogSystem.Error(ex2);
                return false;
            }
            return result;
        }

        private void SetXmlCreatorConfig()
        {
            try
            {
                if (!IS_SET_XML_CONFIG)
                {
                    His.Bhyt.ExportXml.Base.GlobalConfigStore.ListIcdCode_Nds = HisHeinBhytCFG.BHYT_NDS_ICD_CODE__OTHER;
                    His.Bhyt.ExportXml.Base.GlobalConfigStore.ListIcdCode_Nds_Te = HisHeinBhytCFG.BHYT_NDS_ICD_CODE__TE;

                    His.Bhyt.ExportXml.Base.GlobalConfigStore.ListEmployees = new HisEmployeeGet().Get(new HisEmployeeFilterQuery());
                    His.Bhyt.ExportXml.Base.GlobalConfigStore.PathSaveXml = HisHeinApprovalCFG.XML4210_FOLDER_PATH;
                    IS_SET_XML_CONFIG = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public bool FhirExportXML4210(long treatmentId, long branchId)
        {
            bool result = false;
            try
            {
                HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == branchId);

                HisPatientTypeAlterViewFilterQuery filter = new HisPatientTypeAlterViewFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                List<V_HIS_PATIENT_TYPE_ALTER> patientTypeAlters = new HisPatientTypeAlterGet().GetView(filter);
                patientTypeAlters = IsNotNullOrEmpty(patientTypeAlters) ? patientTypeAlters.OrderByDescending(o => o.LOG_TIME).ToList() : null;


                HisServiceReqFilterQuery srFilter = new HisServiceReqFilterQuery();
                srFilter.TREATMENT_ID = treatmentId;
                srFilter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(srFilter);

                List<HIS_DHST> dhsts = new HisDhstGet().GetByTreatmentId(treatmentId);

                His.ExportXml.Base.InputADO ado = new His.ExportXml.Base.InputADO();

                ado.Treatment = new HisTreatmentGet().GetView3ById(treatmentId);
                ado.LastPatientTypeAlter = IsNotNullOrEmpty(patientTypeAlters) ? patientTypeAlters[0] : null;
                ado.ListPatientTypeAlter = IsNotNullOrEmpty(patientTypeAlters) ? patientTypeAlters : null;
                List<V_HIS_SERE_SERV_2> sereServs = new HisSereServGet().GetView2ByTreatmentId(treatmentId);
                ado.ListSereServ = sereServs != null ? sereServs.Where(o => o.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT).ToList() : null;
                ado.Branch = branch;
                ado.SereServTeins = new HisSereServTeinGet().GetViewByTreatmentId(treatmentId);
                ado.Trackings = new HisTrackingGet().GetByTreatmentId(treatmentId);
                ado.SereServPttts = new HisSereServPtttGet().GetViewByTreatmentId(treatmentId);
                ado.BedLogs = new HisBedLogGet().GetViewByTreatmentId(treatmentId);
                List<long> ekipIds = ado.ListSereServ != null ? ado.ListSereServ.Where(o => o.EKIP_ID.HasValue).Select(o => o.EKIP_ID.Value).ToList() : null;
                ado.EkipUsers = new HisEkipUserGet().GetByEkipIds(ekipIds);
                ado.MaterialPackageOption = HisHeinBhytCFG.CALC_MATERIAL_PACKAGE_PRICE_OPTION.ToString();
                ado.MaterialPriceOriginalOption = HisHeinBhytCFG.XML__4210__MATERIAL_PRICE_OPTION;
                ado.MaterialTypes = HisMaterialTypeCFG.DATA;
                ado.ListHeinMediOrg = HisMediOrgCFG.DATA;
                ado.ConfigData = Loader.CONFIGs;
                ado.TotalIcdData = HisIcdCFG.DATA;
                ado.TotalSericeData = HisServiceCFG.DATA_VIEW;
                ado.ListDebate = new HisDebateGet().GetByTreatmentId(treatmentId);
                ado.ListPatientType = HisPatientTypeCFG.DATA;

                if (IsNotNullOrEmpty(dhsts))
                {
                    var dhst = dhsts.OrderByDescending(o => o.EXECUTE_TIME).ThenByDescending(o => o.ID).FirstOrDefault(o => o.WEIGHT.HasValue);
                    if (IsNotNull(dhst))
                    {
                        ado.Dhst = dhst;
                    }
                    else
                    {
                        ado.Dhst = dhsts.OrderByDescending(o => o.EXECUTE_TIME).ThenByDescending(o => o.ID).FirstOrDefault();
                    }
                }
                else
                {
                    ado.Dhst = null;
                }

                if (IsNotNullOrEmpty(serviceReqs))
                {
                    HIS_SERVICE_REQ mainServiceReq = serviceReqs.FirstOrDefault(o => o.IS_MAIN_EXAM == Constant.IS_TRUE);
                    if (IsNotNull(mainServiceReq))
                    {
                        ado.ExamServiceReq = mainServiceReq;
                    }
                    else
                    {
                        HIS_SERVICE_REQ serviceReq = serviceReqs.OrderBy(o => o.START_TIME).FirstOrDefault();
                        foreach (var sr in serviceReqs)
                        {
                            if (string.IsNullOrWhiteSpace(serviceReq.EXECUTE_LOGINNAME) && !string.IsNullOrWhiteSpace(sr.EXECUTE_LOGINNAME))
                            {
                                serviceReq.EXECUTE_LOGINNAME = sr.EXECUTE_LOGINNAME;
                                serviceReq.EXECUTE_USERNAME = sr.EXECUTE_USERNAME;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.ICD_CODE) && !string.IsNullOrWhiteSpace(sr.ICD_CODE))
                            {
                                serviceReq.ICD_CODE = sr.ICD_CODE;
                                serviceReq.ICD_NAME = sr.ICD_NAME;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.ICD_SUB_CODE) && !string.IsNullOrWhiteSpace(sr.ICD_SUB_CODE))
                            {
                                serviceReq.ICD_SUB_CODE = sr.ICD_SUB_CODE;
                                serviceReq.ICD_TEXT = sr.ICD_TEXT;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.PATHOLOGICAL_HISTORY) && !string.IsNullOrWhiteSpace(sr.PATHOLOGICAL_HISTORY))
                            {
                                serviceReq.PATHOLOGICAL_HISTORY = sr.PATHOLOGICAL_HISTORY;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.PATHOLOGICAL_HISTORY_FAMILY) && !string.IsNullOrWhiteSpace(sr.PATHOLOGICAL_HISTORY_FAMILY))
                            {
                                serviceReq.PATHOLOGICAL_HISTORY_FAMILY = sr.PATHOLOGICAL_HISTORY_FAMILY;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.TREATMENT_INSTRUCTION) && !string.IsNullOrWhiteSpace(sr.TREATMENT_INSTRUCTION))
                            {
                                serviceReq.TREATMENT_INSTRUCTION = sr.TREATMENT_INSTRUCTION;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.PART_EXAM) && !string.IsNullOrWhiteSpace(sr.PART_EXAM))
                            {
                                serviceReq.PART_EXAM = sr.PART_EXAM;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.FULL_EXAM) && !string.IsNullOrWhiteSpace(sr.FULL_EXAM))
                            {
                                serviceReq.FULL_EXAM = sr.FULL_EXAM;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.HOSPITALIZATION_REASON) && !string.IsNullOrWhiteSpace(sr.HOSPITALIZATION_REASON))
                            {
                                serviceReq.HOSPITALIZATION_REASON = sr.HOSPITALIZATION_REASON;
                            }
                            if (string.IsNullOrWhiteSpace(serviceReq.PROVISIONAL_DIAGNOSIS) && !string.IsNullOrWhiteSpace(sr.PROVISIONAL_DIAGNOSIS))
                            {
                                serviceReq.PROVISIONAL_DIAGNOSIS = sr.PROVISIONAL_DIAGNOSIS;
                            }
                        }
                    }
                }
                else
                {
                    ado.ExamServiceReq = null;
                }
                

                His.ExportXml.CreateXmlMain xmlMain = new His.ExportXml.CreateXmlMain(ado);

                var memoryStream = xmlMain.RunFhir4210Plus();

                if (memoryStream == null)
                {
                    LogSystem.Error("Tu dong xuat xml4210 Fhir ho so dieu tri: " + ado.Treatment.TREATMENT_CODE + " that bai");
                }
                else
                {
                    var fileName = string.Format("{0}___{1}.xml", Inventec.Common.DateTime.Get.Now().Value, ado.Treatment.TREATMENT_CODE);

                    FileUploadInfo fileUploadInfo = null;
                    try
                    {
                        string folderPath = string.Format("{0}\\{1}", FhirCFG.FHIR_XML4210_FOLDER_PATH, branch.HEIN_MEDI_ORG_CODE);
                        fileUploadInfo = FileUpload.UploadFile(Constant.APPLICATION_CODE, folderPath, memoryStream, fileName, true);
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                    }

                    if (fileUploadInfo == null)
                    {
                        LogSystem.Error("Tai file XML4210 Fhir ho so dieu tri: " + ado.Treatment.TREATMENT_CODE + " len he thong FSS that bai");
                    }
                    else
                    {
                        LogSystem.Info("Xuat xml4210 Fhir ho so dieu tri: " + ado.Treatment.TREATMENT_CODE + " thanh cong");
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
            return result;
        }

        public async Task<bool> ProcessExport2076(HIS_TREATMENT treatment)
        {
            bool result = false;
            //vCong 62522: doi tac dang goi khi phat sinh exception (FSS khi tai file, cong BHXH khi gui) de ghi dung nguon loi
            IntegrationPartner stagePartner = null;
            string stageHeadline = null;
            try
            {
                if (treatment != null && !string.IsNullOrWhiteSpace(treatment.XML2076_URL))
                {
                    stagePartner = IntegrationPartner.FileStorage;
                    stageHeadline = "Tải file XML 2076 từ máy chủ lưu trữ để gửi cổng giám định BHXH thất bại";
                    System.IO.MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(treatment.XML2076_URL);
                    stagePartner = null;
                    if (stream != null)
                    {
                        HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
                        string connect_infor = HisQD130BytCFG.ConnectionInfoQd130Byt(branch.ID);
                        string username = null, password = null, address = null, checkinApi = null;
                        List<string> connectInfors = new List<string>();
                        string logMessage = DescribeConfigMissing();
                        if (string.IsNullOrEmpty(connect_infor))
                        {
                            LogSystem.Warn("Lỗi cấu hình hệ thống HIS.QD_130_BYT.CONNECTION_INFO");

                            if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML2076_RESULT = :param1, XML2076_DESC = :param2 WHERE ID = :param3", (short?)xmlCheckinResultOption.sendFailse, logMessage, treatment.ID))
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
                                if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML2076_RESULT = :param1, XML2076_DESC = :param2 WHERE ID = :param3", (short?)xmlCheckinResultOption.sendFailse, logMessage, treatment.ID))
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
                        string checkInData = System.Convert.ToBase64String(stream.ToArray());

                        His.Bhyt.ExportXml.Base.InputADO ado = new His.Bhyt.ExportXml.Base.InputADO();
                        ado.ListHeinMediOrg = HisMediOrgCFG.DATA;
                        ado.Xml2076Info = new Xml2076Info();
                        ado.Xml2076Info.Branch = branch;
                        ado.Xml2076Info.Username = username;
                        ado.Xml2076Info.Password = password;
                        ado.Xml2076Info.Address = address;
                        ado.Xml2076Info.Xml2076Data = checkInData;

                        //SyncResultADO syncResultADO = this.SendXml2076(ado).Result;
                        His.Bhyt.ExportXml.CreateXmlMain xmlCreator = new His.Bhyt.ExportXml.CreateXmlMain(ado);
                        stagePartner = BHXH_PARTNER;
                        stageHeadline = HEADLINE_SEND_2076;
                        SyncResultADO syncResultADO = await xmlCreator.SendXml2076();
                        stagePartner = null;

                        string sql = "UPDATE HIS_TREATMENT SET XML2076_RESULT = :{0}, XML2076_DESC = :{1} WHERE ID = :{2}";
                        Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                        string query = "";
                        if (syncResultADO != null)
                        {
                            if (!syncResultADO.Success)
                            {
                                LogSystem.Error("Xuất XML 2076 that bai");
                                //vCong 62522: ghi mo ta loi da phan loai nguon (cau hinh / ket noi / tai khoan / cong BHXH tra loi) thay cho cau chung cua thu vien
                                query = String.Format(sql, SqlBind.AddP(sqlParams, (short?)MOS.MANAGER.Config.HisTreatmentCFG.XML2076ResultOption.OPTION1), SqlBind.AddP(sqlParams, DescribeSyncError(syncResultADO, HEADLINE_SEND_2076, XML_DESC_MAX_BYTES)), SqlBind.AddP(sqlParams, treatment.ID));
                            }
                            else
                            {
                                query = String.Format(sql, SqlBind.AddP(sqlParams, (short?)MOS.MANAGER.Config.HisTreatmentCFG.XML2076ResultOption.OPTION2), SqlBind.AddP(sqlParams, null), SqlBind.AddP(sqlParams, treatment.ID));
                                LogSystem.Info("Xuất XML 2076 ho so dieu tri: " + treatment.TREATMENT_CODE + " thanh cong");
                                result = true;
                            }
                        }
                        if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                        {
                            throw new Exception("Cap nhat XML2076_RESULT, XML2076_DESC cho HIS_TREATMENT that bai");
                        }
                    }
                    else
                    {
                        LogSystem.Error("Tai file XML 2076 theo duong dan XML2076_URL that bai");
                        //vCong 62522: may chu luu tru file (FSS) khong tra file -> ghi ro nguon loi
                        string fssDesc = IntegrationErrorMessage.ToShort(IntegrationErrorMessage.NoResponse(IntegrationPartner.FileStorage, "tải file XML 2076 để gửi cổng giám định BHXH"), XML_DESC_MAX_BYTES);
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML2076_RESULT = :param1, XML2076_DESC = :param2 WHERE ID = :param3", (short?)MOS.MANAGER.Config.HisTreatmentCFG.XML2076ResultOption.OPTION1, fssDesc, treatment.ID))
                        {
                            throw new Exception("Update HisTreatment that bai");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                string errorDesc = MOS.MANAGER.Base.MessageUtil.GetMessage(LibraryMessage.Message.Enum.LoiHeThong, param.LanguageCode);
                if (stagePartner != null)
                {
                    //vCong 62522: loi khi tai file tu FSS / goi cong BHXH -> ghi nguon loi (ket noi, phia doi tac, may chu HIS...) thay cho "Loi he thong"
                    errorDesc = IntegrationErrorMessage.ToShort(IntegrationErrorMessage.FromException(ex, stagePartner, null, stageHeadline), XML_DESC_MAX_BYTES);
                }
                if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML2076_RESULT = :param1, XML2076_DESC = :param2 WHERE ID = :param3", (short?)MOS.MANAGER.Config.HisTreatmentCFG.XML2076ResultOption.OPTION1, errorDesc, treatment.ID))
                {
                    throw new Exception("Update HisTreatment that bai");
                }
                return false;
            }
            return result;
        }

        internal async Task<SyncResultADO> SendXml2076(His.Bhyt.ExportXml.Base.InputADO data)
        {
            SyncResultADO sResult = new SyncResultADO();
            try
            {
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data));
                if (data == null || data.Xml2076Info == null || string.IsNullOrEmpty(data.Xml2076Info.Username) || string.IsNullOrEmpty(data.Xml2076Info.Password) || string.IsNullOrEmpty(data.Xml2076Info.Address))
                {
                    sResult.ErrorCode = Xml2076Info.CodeLoiCauHinhHeThong;
                    sResult.Message = Xml2076Info.Text01;
                    return sResult;
                }
                if (dicLoginResultByUserName.ContainsKey(data.Xml2076Info.Username))
                {
                    plv = dicLoginResultByUserName[data.Xml2076Info.Username];
                }
                else
                    plv = null;
                var expires_in = plv != null ? System.Convert.ToDateTime(plv.APIKey.expires_in) : DateTime.MinValue;
                if (plv == null || DateTime.Now >= expires_in)
                    sResult = await RegisToken(data.Xml2076Info.Username, data.Xml2076Info.Password, data.Xml2076Info.Address);
                if (!dicLoginResultByUserName.ContainsKey(data.Xml2076Info.Username))
                {
                    dicLoginResultByUserName.Add(data.Xml2076Info.Username, plv);
                }
                else
                    dicLoginResultByUserName[data.Xml2076Info.Username] = plv;
                if ((plv == null || (plv != null && plv.maKetQua == "401")) && sResult != null && !sResult.Success)
                    return sResult;
                //if (string.IsNullOrEmpty(data.checkInData))
                //{
                //    sResult.ErrorCode = ServerInfo.CodeLoiTaoDuLieuXML;
                //    sResult.Message = ServerInfo.Text04;
                //    return sResult;
                //}
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => plv), plv));
                using (var client = new HttpClient())
                {
                    //string requestUri = data.serverInfo.checkinApi ?? "api/ChungTuGW/GuiHoSoChungTu";
                    string requestUri = "api/ChungTuGW/GuiHoSoChungTu";
                    string fullrequestUri = data.Xml2076Info.Address + requestUri;
                    //int index = data.Xml2076Info.Address.IndexOf('/', data.Xml2076Info.Address.IndexOf("//") + 2);
                    //if (index > 0)
                    //{
                    //    string extension = data.Xml2076Info.Address.Substring(index);
                    //    if (!requestUri.Contains(extension))
                    //    {
                    //        fullrequestUri = extension + requestUri;
                    //    }
                    //}
                    var values = new Dictionary<string, string>
                    {
                           { "accessToken", plv.APIKey.access_token },
                           { "tokenId", plv.APIKey.id_token },
                           { "passwordHash", ConvertStringToMD5(data.Xml2076Info.Password) }
                        };
                    client.BaseAddress = new Uri(data.Xml2076Info.Address);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    foreach (var kvp in values)
                    {
                        //client.DefaultRequestHeaders.Add(kvp.Key, kvp.Value);
                    }
                    var resp = client.PostAsync(fullrequestUri,
                        new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new Xml2076InputADO()
                        {
                            token = plv.APIKey.access_token,
                            id_token = plv.APIKey.id_token,
                            username = data.Xml2076Info.Username,
                            password = ConvertStringToMD5(data.Xml2076Info.Password),
                            loaiHs = "39",
                            maCskcb = data.Xml2076Info.Branch.HEIN_MEDI_ORG_CODE,
                            fileHs = Encoding.UTF8.GetBytes(data.Xml2076Info.Xml2076Data)
                        })
                        , Encoding.UTF8, "application/json")).Result;

                    if (resp == null || !resp.IsSuccessStatusCode)
                    {
                        int statusCode = resp.StatusCode.GetHashCode();
                        sResult.ErrorCode = Xml2076Info.CodeLoiGoiApiGuiHoSo;
                        sResult.Message = Xml2076Info.Text06;
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Lỗi khi gọi API: {0}. StatusCode: {1}", fullrequestUri, statusCode));
                        return sResult;
                    }
                    string responseData = resp.Content.ReadAsStringAsync().Result;
                    Xml2076ResultADO result = JsonConvert.DeserializeObject<Xml2076ResultADO>(responseData);
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => responseData), responseData));
                    if (result == null)
                    {
                        sResult.ErrorCode = Xml2076Info.CodeKhongXacDinh;
                        sResult.Message = string.Format("Lỗi khi gọi API. Response {0}:", responseData);
                        return sResult;
                    }
                    else
                    {
                        if (result.MaKetQua != "200")
                        {
                            sResult.ErrorCode = Xml2076Info.CodeLoiDoHeThongBHYTTraVe;
                            sResult.Message = Xml2076Info.Text05;
                        }
                        else
                        {
                            sResult.CheckCode = result.MaGD;
                            sResult.Success = true;
                        }
                        //else if (!string.IsNullOrEmpty(result.thongDiep) && result.thongDiep != "Tiếp nhận thành công")
                        //{
                        //    sResult.ErrorCode = ServerInfo.CodeLoiGoiApiGuiHoSo;
                        //    sResult.Message = string.Format("{0}: {1}", ServerInfo.Text06, result.thongDiep);
                        //}

                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return sResult;
        }

        private static string ConvertStringToMD5(string password)
        {
            string s_PasswordMD5 = string.Empty;
            try
            {
                byte[] encodedPassword = new UTF8Encoding().GetBytes(password);
                byte[] hash = ((HashAlgorithm)CryptoConfig.CreateFromName("MD5")).ComputeHash(encodedPassword);
                s_PasswordMD5 = BitConverter.ToString(hash).Replace("-", string.Empty);
            }
            catch (Exception)
            {
                LogSystem.Error("Lỗi khi convert chuỗi sang dạng mã hóa md5.");
            }
            return s_PasswordMD5;
        }

        private async Task<SyncResultADO> RegisToken(string loginname, string password, string addressBase)
        {
            SyncResultADO sResult = new SyncResultADO();
            try
            {
                try
                {
                    Inventec.Common.Logging.LogSystem.Debug("RegisToken.1");
                    ServicePointManager
                 .ServerCertificateValidationCallback +=
                 (sender, cert, chain, sslPolicyErrors) => true;
                    System.Net.ServicePointManager.SecurityProtocol =
            SecurityProtocolType.Tls12 |
            SecurityProtocolType.Tls11 |
            SecurityProtocolType.Tls;
                    Inventec.Common.Logging.LogSystem.Debug("RegisToken.2");
                }
                catch (Exception exx)
                {
                    LogSystem.Warn("ServicePointManager.ServerCertificateValidationCallback error:", exx);
                }

                using (var client = new HttpClient())
                {
                    Inventec.Common.Logging.LogSystem.Error("Bat dau HttpClient ");
                    client.BaseAddress = new Uri(addressBase);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var values = new Dictionary<string, string>
                        {
                           { "username", loginname },
                           { "password", ConvertStringToMD5(password) }
                        };
                    var content = new FormUrlEncodedContent(values);

                    Inventec.Common.Logging.LogSystem.Error("Bat dau PostAsync HttpResponseMessage ");
                    HttpResponseMessage response = await client.PostAsync("api/token/take", content);

                    Inventec.Common.Logging.LogSystem.Error("Ket thuc PostAsync HttpResponseMessage");
                    if (response.IsSuccessStatusCode)
                    {
                        plv = response.Content.ReadAsAsync<LoginResultLDO>().Result;
                    }
                    else
                    {
                        sResult.ErrorCode = ServerInfo.CodeTaiKhoanKhongHopLe;
                        sResult.Message = ServerInfo.Text03;
                        LogSystem.Error("Dang nhap That Bai >>>> :" + content);
                    }
                }
            }
            catch (Exception ex)
            {
                sResult.ErrorCode = ServerInfo.CodeLoiKetNoiHeThongBHYT;
                sResult.Message = ServerInfo.Text02;
                LogSystem.Error("Dang nhap That Bai >>>> :" + ex);
            }
            if (plv != null && plv.maKetQua == "401")
            {
                sResult.ErrorCode = ServerInfo.CodeTaiKhoanKhongHopLe;
                sResult.Message = ServerInfo.Text03;
                LogSystem.Warn("Dang ky token that bai");
            }
            return sResult;
        }
    }
}
