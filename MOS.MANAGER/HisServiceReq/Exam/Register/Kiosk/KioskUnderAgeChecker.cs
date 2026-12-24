using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisServiceReq.Exam.Register.Kiosk
{
    /// <summary>
    /// Tu choi dang ky tu ki-ot voi nguoi benh duoi nguong tuoi khi ki-ot dat che do chan (TK-653)
    /// </summary>
    class KioskUnderAgeChecker : BusinessBase
    {
        internal KioskUnderAgeChecker()
            : base()
        {

        }

        internal KioskUnderAgeChecker(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Tra ve true neu duoc phep dang ky
        /// </summary>
        internal bool IsAllowRegister(HisExamRegisterKioskSDO data, HisServiceReqExamRegisterSDO registerSdo)
        {
            try
            {
                if (data == null || data.CardSDO == null || registerSdo == null || !UnderAgeWarningCFG.IS_BLOCK_KIOSK)
                {
                    return true;
                }

                int threshold = UnderAgeWarningCFG.THRESHOLD;
                //Ngay sinh may tram gui len la dung ngay ki-ot dang hien va da kiem
                long dob = data.CardSDO.Dob;
                if (dob <= 0 && data.CardSDO.PatientId.HasValue)
                {
                    HIS_PATIENT patient = new HisPatientGet().GetById(data.CardSDO.PatientId.Value);
                    dob = patient != null ? patient.DOB : 0;
                }

                if (UnderAgeWarningCFG.IsUnderAge(dob, registerSdo.InstructionTime, threshold))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_NguoiBenhDuoiTuoiKhongDangKyQuaKiosk, threshold.ToString());
                    return false;
                }
            }
            catch (Exception ex)
            {
                //Loi trong luc kiem thi cho dang ky tiep
                LogSystem.Error(ex);
            }
            return true;
        }
    }
}
