using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment.Lock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment
{
    class HisTreatmentTransferXml : BusinessBase
    {
        internal HisTreatmentTransferXml()
            : base()
        {

        }

        internal HisTreatmentTransferXml(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// Gui thong tin ho so sang he thong cu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Run(List<long> ids)
        {
            bool result = true;
            try
            {
                bool valid = true;
                HisTreatmentCheck check = new HisTreatmentCheck(param);
                HisTreatmentLockSendDataXml sendData = new HisTreatmentLockSendDataXml();

                List<HIS_TREATMENT> listData = new List<HIS_TREATMENT>();
                valid = valid && IsNotNullOrEmpty(ids);
                valid = valid && check.VerifyIds(ids, listData);
                if (valid)
                {
                    List<string> errorTreatments = new List<string>();
                    List<string> errorMessages = new List<string>();
                    List<string> notBhytTreatments = new List<string>();
                    foreach (var treatment in listData)
                    {
                        if (sendData.Run(treatment))
                        {
                            continue;
                        }
                        errorTreatments.Add(treatment.TREATMENT_CODE);
                        //vCong 62522: ly do loi da phan loai nguon (cau hinh/dang nhap, ket noi, he thong nhan tra loi)
                        string errorMessage = sendData.LastErrorMessage;
                        if (String.IsNullOrWhiteSpace(errorMessage))
                        {
                            if (String.IsNullOrWhiteSpace(Config.HisHeinApprovalCFG.SYNC_XML_FPT_OPTION))
                            {
                                errorMessage = "Chưa khai báo cấu hình MOS.HIS_HEIN_APPROVAL.SYNC_XML_FPT_OPTION (thông tin kết nối hệ thống dữ liệu XML)";
                            }
                            else if (treatment.TDL_PATIENT_TYPE_ID != Config.HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                            {
                                notBhytTreatments.Add(treatment.TREATMENT_CODE);
                            }
                        }
                        if (!String.IsNullOrWhiteSpace(errorMessage) && !errorMessages.Contains(errorMessage))
                        {
                            errorMessages.Add(errorMessage);
                        }
                    }
                    if (IsNotNullOrEmpty(notBhytTreatments))
                    {
                        errorMessages.Add(string.Format("Các hồ sơ không phải đối tượng BHYT, không thuộc diện đồng bộ dữ liệu XML: {0}", string.Join(", ", notBhytTreatments)));
                    }

                    if (IsNotNullOrEmpty(errorTreatments))
                    {
                        string codeStr = string.Join(",", errorTreatments);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacHoSoDongBoThatBai, codeStr);
                        foreach (string msg in errorMessages)
                        {
                            MOS.MANAGER.Base.IntegrationError.IntegrationErrorUtil.Add(param, msg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
