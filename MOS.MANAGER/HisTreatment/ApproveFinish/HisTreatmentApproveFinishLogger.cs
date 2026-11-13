using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using System;

namespace MOS.MANAGER.HisTreatment.ApproveFinish
{
    /// <summary>
    /// Ghi nhat ky duyet/bo duyet du dieu kien ra vien vao HIS_TREATMENT_LOGGING.
    /// Ap dung cho moi vien, khong gan cau hinh (xem PTTK_TBD_Thanh_Toan_Vien_Phi_Truoc_Ket_Thuc_Dieu_Tri).
    /// </summary>
    class HisTreatmentApproveFinishLogger : BusinessBase
    {
        internal const string LOG_TYPE_CODE__APPROVE_FINISH = "AF";
        internal const string LOG_TYPE_CODE__UNAPPROVE_FINISH = "UF";

        internal HisTreatmentApproveFinishLogger()
            : base()
        {

        }

        internal HisTreatmentApproveFinishLogger(CommonParam paramLogger)
            : base(paramLogger)
        {

        }

        /// <summary>
        /// Ghi mot dong nhat ky cho dot dieu tri.
        /// Ghi that bai khong chan nghiep vu duyet: thieu danh muc loai nhat ky hoac loi ghi
        /// chi canh bao vao log he thong, vi buoc nay chay cho moi vien.
        /// </summary>
        internal void Write(HIS_TREATMENT treatment, string logTypeCode)
        {
            try
            {
                if (treatment == null)
                {
                    return;
                }

                long treatmentId = treatment.ID;
                this.WriteEventLog(treatment, logTypeCode);

                HIS_TREATMENT_LOG_TYPE logType = DAOWorker.HisTreatmentLogTypeDAO.GetByCode(logTypeCode, new HisTreatmentLogTypeSO());
                if (logType == null)
                {
                    LogSystem.Warn("Khong tim thay loai nhat ky dot dieu tri, bo qua ghi nhat ky duyet du dieu kien ra vien."
                        + LogUtil.TraceData("logTypeCode", logTypeCode)
                        + LogUtil.TraceData("treatmentId", treatmentId));
                    return;
                }

                HIS_TREATMENT_LOGGING logging = new HIS_TREATMENT_LOGGING();
                logging.TREATMENT_ID = treatmentId;
                logging.TREATMENT_LOG_TYPE_ID = logType.ID;
                logging.LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                logging.USER_TIME = Inventec.Common.DateTime.Get.Now();

                // Dung CommonParam rieng de loi ghi nhat ky khong lam hong ket qua tra ve cua API duyet.
                if (!new MOS.MANAGER.HisTreatmentLogging.HisTreatmentLoggingCreate(new CommonParam()).Create(logging))
                {
                    LogSystem.Warn("Ghi nhat ky duyet du dieu kien ra vien that bai."
                        + LogUtil.TraceData("logTypeCode", logTypeCode)
                        + LogUtil.TraceData("treatmentId", treatmentId));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Ghi vet vao Nhat ky tac dong - day la noi nguoi dung tra cuu thao tac duyet.
        /// Nhat ky dot dieu tri ben duoi van duoc ghi, nhung chi de lay lai thoi diem
        /// duyet gan nhat khi in bang ke (Nhat ky tac dong la van ban tu do, khong truy van duoc).
        /// </summary>
        private void WriteEventLog(HIS_TREATMENT treatment, string logTypeCode)
        {
            try
            {
                EventLog.Enum logEnum = logTypeCode == LOG_TYPE_CODE__UNAPPROVE_FINISH
                    ? EventLog.Enum.HisTreatment_BoDuyetDuDieuKienRaVien
                    : EventLog.Enum.HisTreatment_DuyetDuDieuKienRaVien;
                new EventLogGenerator(logEnum).TreatmentCode(treatment.TREATMENT_CODE).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
    }
}
