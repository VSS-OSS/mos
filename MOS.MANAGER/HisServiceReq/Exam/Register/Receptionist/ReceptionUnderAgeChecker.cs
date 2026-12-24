using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Exam.Register.Receptionist
{
    /// <summary>
    /// Tu choi luu tiep don tu quay voi nguoi benh duoi nguong tuoi khi quay dat che do chan (TK-653)
    /// </summary>
    class ReceptionUnderAgeChecker : BusinessBase
    {
        internal ReceptionUnderAgeChecker()
            : base()
        {

        }

        internal ReceptionUnderAgeChecker(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Tra ve true neu duoc phep luu
        /// </summary>
        /// <param name="profile">Thong tin tiep don</param>
        /// <param name="serviceReqDetails">Dich vu, phong kham da chon. Null khi chi tao ho so</param>
        internal bool IsAllowRegister(HisPatientProfileSDO profile, List<ServiceReqDetailSDO> serviceReqDetails)
        {
            try
            {
                if (profile == null || profile.HisPatient == null || !UnderAgeWarningCFG.IS_BLOCK_RECEPTION || !this.IsNeedCheck(profile.ReceptionSource))
                {
                    return true;
                }

                if (profile.HisTreatment != null && profile.HisTreatment.IS_EMERGENCY == Constant.IS_TRUE && UnderAgeWarningCFG.IS_IGNORE_EMERGENCY)
                {
                    return true;
                }

                List<long> roomIds = serviceReqDetails != null
                    ? serviceReqDetails.Where(o => o.RoomId.HasValue && o.RoomId.Value > 0).Select(o => o.RoomId.Value).Distinct().ToList()
                    : null;
                if (UnderAgeWarningCFG.IsExcludedRooms(roomIds))
                {
                    return true;
                }

                int threshold = UnderAgeWarningCFG.THRESHOLD;
                long time = profile.TreatmentTime > 0 ? profile.TreatmentTime : Inventec.Common.DateTime.Get.Now().Value;
                if (UnderAgeWarningCFG.IsUnderAge(profile.HisPatient.DOB, time, threshold))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_NguoiBenhDuoiTuoiKhongDuocLuuTiepDon, threshold.ToString());
                    return false;
                }
            }
            catch (Exception ex)
            {
                //Loi trong luc kiem thi cho luu tiep
                LogSystem.Error(ex);
            }
            return true;
        }

        /// <summary>
        /// Xet khoa ServerCheck va man hinh gui yeu cau
        /// </summary>
        private bool IsNeedCheck(long? receptionSource)
        {
            UnderAgeWarningCFG.ServerCheckOption option = UnderAgeWarningCFG.SERVER_CHECK;
            if (option == UnderAgeWarningCFG.ServerCheckOption.NONE)
            {
                return false;
            }
            if (receptionSource == HisPatientProfileSDO.RECEPTION_SOURCE__REGISTER_V2)
            {
                return true;
            }
            if (receptionSource == HisPatientProfileSDO.RECEPTION_SOURCE__REGISTER_V1)
            {
                return UnderAgeWarningCFG.IS_APPLY_REGISTER_V1;
            }
            return option == UnderAgeWarningCFG.ServerCheckOption.ALL;
        }
    }
}
