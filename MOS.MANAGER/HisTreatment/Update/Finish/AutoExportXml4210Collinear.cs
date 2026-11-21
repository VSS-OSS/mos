using His.Bhyt.ExportXml;
using His.Bhyt.ExportXml.Base;
using Inventec.Common.Logging;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisDebate;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServPttt;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisTracking;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.DateTime;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisTreatment.Update.Finish
{
    public class AutoExportXml4210Collinear : BusinessBase
    {
        private static bool IS_SET_XML_CONFIG = false;

        public void Run(long treatmentId, string treatmentCode, string patientCode, HIS_BRANCH branch, HIS_PATIENT_TYPE_ALTER pta)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(HisTreatmentCFG.XML4210_COLLINEAR_FOLDER_PATH) || pta.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                {
                    return;
                }
                string fileStoreLocation = $"{HisTreatmentCFG.XML4210_COLLINEAR_FOLDER_PATH}\\{branch.HEIN_MEDI_ORG_CODE}";
                HIS_TREATMENT_TYPE hIS_TREATMENT_TYPE = HisTreatmentTypeCFG.DATA.Where((HIS_TREATMENT_TYPE o) => o.ID == pta.TREATMENT_TYPE_ID).FirstOrDefault();
                List<HIS_DHST> byTreatmentId = new HisDhstGet().GetByTreatmentId(treatmentId);
                V_HIS_HEIN_APPROVAL v_HIS_HEIN_APPROVAL = new V_HIS_HEIN_APPROVAL();
                v_HIS_HEIN_APPROVAL.ADDRESS = pta.ADDRESS;
                v_HIS_HEIN_APPROVAL.BRANCH_ID = branch.ID;
                v_HIS_HEIN_APPROVAL.HAS_BIRTH_CERTIFICATE = pta.HAS_BIRTH_CERTIFICATE;
                v_HIS_HEIN_APPROVAL.HEIN_CARD_FROM_TIME = pta.HEIN_CARD_FROM_TIME.Value;
                v_HIS_HEIN_APPROVAL.HEIN_CARD_NUMBER = pta.HEIN_CARD_NUMBER;
                v_HIS_HEIN_APPROVAL.HEIN_CARD_TO_TIME = pta.HEIN_CARD_TO_TIME.Value;
                v_HIS_HEIN_APPROVAL.HEIN_MEDI_ORG_CODE = pta.HEIN_MEDI_ORG_CODE;
                v_HIS_HEIN_APPROVAL.HEIN_MEDI_ORG_NAME = pta.HEIN_MEDI_ORG_NAME;
                v_HIS_HEIN_APPROVAL.HEIN_TREATMENT_TYPE_CODE = hIS_TREATMENT_TYPE.HEIN_TREATMENT_TYPE_CODE;
                v_HIS_HEIN_APPROVAL.JOIN_5_YEAR = pta.JOIN_5_YEAR;
                v_HIS_HEIN_APPROVAL.LEVEL_CODE = pta.LEVEL_CODE;
                v_HIS_HEIN_APPROVAL.LIVE_AREA_CODE = pta.LIVE_AREA_CODE;
                v_HIS_HEIN_APPROVAL.PAID_6_MONTH = pta.PAID_6_MONTH;
                v_HIS_HEIN_APPROVAL.PATIENT_ID = pta.TDL_PATIENT_ID;
                v_HIS_HEIN_APPROVAL.RIGHT_ROUTE_CODE = pta.RIGHT_ROUTE_CODE;
                v_HIS_HEIN_APPROVAL.RIGHT_ROUTE_TYPE_CODE = pta.RIGHT_ROUTE_TYPE_CODE;
                v_HIS_HEIN_APPROVAL.TREATMENT_TYPE_ID = pta.TREATMENT_TYPE_ID;
                InputADO inputADO = new InputADO();
                inputADO.HeinApprovals = new List<V_HIS_HEIN_APPROVAL> { v_HIS_HEIN_APPROVAL };
                HisSereServView2FilterQuery hisSereServView2FilterQuery = new HisSereServView2FilterQuery();
                hisSereServView2FilterQuery.TREATMENT_ID = treatmentId;
                hisSereServView2FilterQuery.PATIENT_TYPE_ID = HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
                inputADO.ListSereServ = new HisSereServGet().GetView2(hisSereServView2FilterQuery);
                inputADO.Treatment = new HisTreatmentGet().GetView3ById(treatmentId);
                inputADO.Dhst = (IsNotNullOrEmpty(byTreatmentId) ? (byTreatmentId.OrderByDescending((HIS_DHST o) => o.ID).FirstOrDefault((HIS_DHST o) => o.WEIGHT.HasValue) ?? byTreatmentId.OrderByDescending((HIS_DHST o) => o.ID).FirstOrDefault()) : null);
                inputADO.Branch = branch;
                inputADO.SereServTeins = new HisSereServTeinGet().GetViewByTreatmentId(treatmentId);
                inputADO.Trackings = new HisTrackingGet().GetByTreatmentId(treatmentId);
                inputADO.SereServPttts = new HisSereServPtttGet().GetViewByTreatmentId(treatmentId);
                inputADO.BedLogs = new HisBedLogGet().GetViewByTreatmentId(treatmentId);
                inputADO.ListDebate = new HisDebateGet().GetByTreatmentId(treatmentId);
                inputADO.ListDhsts = byTreatmentId;
                List<long> list = ((inputADO.ListSereServ != null) ? (from s in inputADO.ListSereServ
                    where s.EKIP_ID.HasValue
                    select s.EKIP_ID.Value).ToList() : null);
                if (IsNotNullOrEmpty(list))
                {
                    inputADO.EkipUsers = new HisEkipUserGet().GetByEkipIds(list);
                }
                bool flag = HisHeinBhytCFG.CALC_MATERIAL_PACKAGE_PRICE_OPTION == HisHeinBhytCFG.CalcMaterialPackagePriceOption.NO_CONSTRAINT_ROOM;
                inputADO.MaterialPackageOption = (flag ? "1" : null);
                inputADO.MaterialPriceOriginalOption = HisHeinBhytCFG.XML__4210__MATERIAL_PRICE_OPTION;
                inputADO.MaterialStentRatio = HisHeinBhytCFG.XML__4210__MATERIAL_STENT_RATIO_OPTION;
                inputADO.TenBenhOption = HisHeinBhytCFG.XML_EXPORT__TEN_BENH_OPTION;
                inputADO.MaterialTypes = HisMaterialTypeCFG.DATA;
                inputADO.HeinServiceTypeCodeNoTutorial = HisHeinBhytCFG.XML_EXPORT__HEIN_CODE_NO_TUTORIAL;
                inputADO.XMLNumbers = HisHeinBhytCFG.XML_EXPORT__NUMBER;
                inputADO.MaterialStent2Limit = HisHeinBhytCFG.XML_EXPORT__MATERIAL_STENT2_LIMIT_OPTION;
                inputADO.IsTreatmentDayCount6556 = HisHeinBhytCFG.IS_TREATMENT_DAY_COUNT_6556;
                inputADO.ListHeinMediOrg = HisMediOrgCFG.DATA;
                inputADO.MaBacSiOption = HisHeinBhytCFG.MA_BAC_SI_EXAM_OPTION;
                inputADO.ConfigData = Loader.CONFIGs;
                inputADO.TotalIcdData = HisIcdCFG.DATA;
                inputADO.TotalSericeData = HisServiceCFG.DATA_VIEW;
                inputADO.ListHeinServiceType = HisHeinServiceTypeCFG.DATA;
                SetXmlCreatorConfig();
                CreateXmlMain createXmlMain = new CreateXmlMain(inputADO);
                string messageError = "";
                MemoryStream memoryStream = createXmlMain.Run4210PlusCollinear(ref messageError);
                string format = "UPDATE HIS_TREATMENT SET COLLINEAR_XML4210_URL = :{0}, COLLINEAR_XML4210_RESULT = :{1}, COLLINEAR_XML4210_DESC= :{2} WHERE ID = :{3}";
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string text = "";
                if (memoryStream == null)
                {
                    LogSystem.Error("Tu dong xuat XML thong tuyen that bai");
                    text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, 2L), SqlBind.AddP(dictionary, messageError), SqlBind.AddP(dictionary, treatmentId));
                }
                else
                {
                    string fileName = $"{Inventec.Common.DateTime.Get.Now().Value}___{treatmentCode}___{patientCode}.xml";
                    FileUploadInfo fileUploadInfo = null;
                    try
                    {
                        fileUploadInfo = FileUpload.UploadFile("MOS", fileStoreLocation, memoryStream, fileName, keepOriginalFile: true);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                    if (fileUploadInfo == null)
                    {
                        LogSystem.Error("Tai file XML4210 thong tuyen len he thong FSS that bai");
                        text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, 2L), SqlBind.AddP(dictionary, MessageUtil.GetMessage(Message.Enum.HisTreatment_UploadXml4210ThatBai, base.param.LanguageCode)), SqlBind.AddP(dictionary, treatmentId));
                    }
                    else
                    {
                        text = string.Format(format, SqlBind.AddP(dictionary, fileUploadInfo.Url), SqlBind.AddP(dictionary, 1L), SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, treatmentId));
                        LogSystem.Info("Xuat XML thong tuyen ho so dieu tri: " + treatmentCode + " thanh cong");
                    }
                }
                if (!DAOWorker.SqlDAO.Execute(text, dictionary))
                {
                    LogSystem.Error("Cap nhat XML4210 URL cho HIS_TREATMENT that bai");
                }
            }
            catch (Exception ex2)
            {
                LogSystem.Error(ex2);
            }
        }

        private void SetXmlCreatorConfig()
        {
            try
            {
                if (!IS_SET_XML_CONFIG)
                {
                    GlobalConfigStore.ListIcdCode_Nds = HisHeinBhytCFG.BHYT_NDS_ICD_CODE__OTHER;
                    GlobalConfigStore.ListIcdCode_Nds_Te = HisHeinBhytCFG.BHYT_NDS_ICD_CODE__TE;

                    GlobalConfigStore.ListEmployees = new HisEmployeeGet().Get(new HisEmployeeFilterQuery());
                    GlobalConfigStore.PathSaveXml = HisHeinApprovalCFG.XML4210_FOLDER_PATH;
                    IS_SET_XML_CONFIG = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
