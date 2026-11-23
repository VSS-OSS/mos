using His.Bhyt.ExportXml;
using His.Bhyt.ExportXml.Base;
using Inventec.Common.Logging;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBaby;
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
    class AutoExportXml2076Processor : BusinessBase
    {

        public void Run(long treatmentId)
        {
            try
            {
                if (!HisHeinApprovalCFG.IS_AUTO_EXPORT_XML || string.IsNullOrWhiteSpace(HisTreatmentCFG.XML2076_FOLDER_PATH))
                {
                    return;
                }
                V_HIS_TREATMENT_10 treatment = new HisTreatmentGet().GetView10ById(treatmentId);
                if (treatment == null || treatment.IS_PAUSE != 1 || ((!treatment.IS_HAS_BABY.HasValue || !(treatment.IS_HAS_BABY.Value == 1m)) && treatment.TDL_TREATMENT_TYPE_ID != 3 && treatment.TDL_TREATMENT_TYPE_ID != 2 && treatment.TDL_TREATMENT_TYPE_ID != 4 && treatment.TREATMENT_END_TYPE_EXT_ID != 2 && treatment.TREATMENT_END_TYPE_EXT_ID != 1))
                {
                    return;
                }
                HIS_BRANCH hIS_BRANCH = HisBranchCFG.DATA.FirstOrDefault((HIS_BRANCH o) => o.ID == treatment.BRANCH_ID);
                List<V_HIS_BABY> babys = null;
                string fileStoreLocation = $"{HisTreatmentCFG.XML2076_FOLDER_PATH}\\{hIS_BRANCH.HEIN_MEDI_ORG_CODE}";
                if (treatment.IS_HAS_BABY.HasValue && (long)treatment.IS_HAS_BABY.Value == 1)
                {
                    babys = new HisBabyGet().GetViewByTreatmentId(treatment.ID);
                }
                InputADO inputADO = new InputADO();
                inputADO.AcsUsers = AcsUserCFG.DATA;
                inputADO.Babys = babys;
                inputADO.Branch = hIS_BRANCH;
                inputADO.Treatment2076 = treatment;
                inputADO.Employees = HisEmployeeCFG.DATA;
                CreateXmlMain createXmlMain = new CreateXmlMain(inputADO);
                string messageError = "";
                MemoryStream memoryStream = createXmlMain.Run2076Plus(ref messageError);
                string format = "UPDATE HIS_TREATMENT SET XML2076_URL = :{0}, XML2076_DESC= :{1} WHERE ID = :{2}";
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string text = "";
                if (memoryStream == null)
                {
                    LogSystem.Error("Tu dong xuat XML2076 that bai");
                    text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, messageError), SqlBind.AddP(dictionary, treatmentId));
                }
                else
                {
                    string fileName = $"{Inventec.Common.DateTime.Get.Now().Value}___{treatment.TREATMENT_CODE}___{treatment.TDL_PATIENT_CODE}.xml";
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
                        LogSystem.Error("Tai file XML2076 len he thong FSS that bai");
                        text = string.Format(format, SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, MessageUtil.GetMessage(Message.Enum.HisTreatment_UploadXml2076ThatBai, base.param.LanguageCode)), SqlBind.AddP(dictionary, treatmentId));
                    }
                    else
                    {
                        text = string.Format(format, SqlBind.AddP(dictionary, fileUploadInfo.Url), SqlBind.AddP(dictionary, ""), SqlBind.AddP(dictionary, treatmentId));
                        LogSystem.Info("Xuat xml2076 ho so dieu tri: " + treatment.TREATMENT_CODE + " thanh cong");
                    }
                }
                if (!DAOWorker.SqlDAO.Execute(text, dictionary))
                {
                    LogSystem.Error("Cap nhat XML2076 URL cho HIS_TREATMENT that bai");
                }
            }
            catch (Exception ex2)
            {
                LogSystem.Error(ex2);
            }
        }

    }
}
