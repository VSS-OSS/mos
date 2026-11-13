using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisServiceReq;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Update.Chronic
{
    /// <summary>
    /// Xac dinh thoi diem cua dong dien dieu tri "Dieu tri ngoai tru" sinh ra boi co "man tinh".
    ///
    /// Nghiep vu: thoi diem nay phai la thoi diem BAT DAU CONG KHAM, khong phai thoi diem
    /// he thong va cung khong phai "Thoi gian ra" tren form. Ly do:
    ///   - Benh nhan man tinh kham don vao cung mot luc, bac si thuong sua thoi gian ket thuc
    ///     som hon thuc te 5-15 phut --> lay thoi diem he thong se lon hon thoi gian ket thuc.
    ///   - LOG_TIME cua dong dien dieu tri dau tien tro thanh HIS_TREATMENT.CLINICAL_IN_TIME
    ///     (HisTreatmentUtil.SetTdl), ma HisTreatmentFinishCheck.IsValidOutTime chan neu
    ///     CLINICAL_IN_TIME > OUT_TIME --> khong luu duoc ho so.
    ///   - Lay bang "Thoi gian ra" thi CLINICAL_IN_TIME == OUT_TIME, dot dieu tri dai 0 phut.
    /// Thoi diem bat dau cong kham luon nho hon thoi gian ket thuc nen an toan tuyet doi.
    /// </summary>
    internal static class ChronicOutPatientTimeUtil
    {
        /// <summary>
        /// Lay thoi diem bat dau cong kham cua ho so dieu tri (yyyyMMddHHmmss).
        ///
        /// Uu tien cong kham chinh (IS_MAIN_EXAM = 1), khong co thi lay cong kham bat dau
        /// som nhat - cung quy uoc voi HisTreatmentFinish.ProcessAutoChangeMainExam.
        /// Voi moi cong kham: START_TIME, khong co thi INTRUCTION_TIME (cung quy uoc voi
        /// HisServiceReqUpdateFinish khi ket thuc y lenh).
        ///
        /// Tra ve null khi ho so khong co cong kham nao.
        /// </summary>
        internal static Nullable<long> GetExamStartTime(long treatmentId, CommonParam param)
        {
            try
            {
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                filter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                List<HIS_SERVICE_REQ> examReqs = new HisServiceReqGet(param).Get(filter);
                if (examReqs == null || examReqs.Count == 0)
                {
                    return null;
                }

                List<HIS_SERVICE_REQ> mainExams = examReqs.Where(o => o.IS_MAIN_EXAM == Constant.IS_TRUE).ToList();
                List<HIS_SERVICE_REQ> candidates = mainExams.Count > 0 ? mainExams : examReqs;

                HIS_SERVICE_REQ target = candidates
                    .OrderBy(o => GetStartTime(o))
                    .ThenBy(o => o.ID)
                    .FirstOrDefault();
                if (target == null)
                {
                    return null;
                }

                long startTime = GetStartTime(target);
                return startTime > 0 ? new Nullable<long>(startTime) : null;
            }
            catch (Exception ex)
            {
                //Khong lam that bai thao tac danh dau man tinh chi vi khong tra duoc cong kham,
                //ham goi se tu dung phuong an du phong
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Chan DUOI cho LOG_TIME cua dong dien dieu tri. Hai rang buoc bat buoc phai thoa,
        /// neu khong HisPatientTypeAlterCreate se tu choi tao ban ghi:
        ///   - HisPatientTypeAlterCheck.IsValidTime:        LOG_TIME >= HIS_TREATMENT.IN_TIME
        ///     (loi "Thoi gian khong duoc nho hon thoi gian vao vien")
        ///   - HisPatientTypeAlterCheck.CheckDepartmentInTime: LOG_TIME >= DEPARTMENT_IN_TIME
        ///     (loi "Thoi gian xac lap doi tuong nho hon thoi gian vao khoa")
        ///
        /// Rat quan trong voi ho so da chuyen khoa: thoi diem bat dau cong kham co the som hon
        /// han thoi diem vao khoa hien tai --> phai lui moc ve chan duoi thay vi de bi chan.
        /// Lay khoa cuoi cung cua ho so lam chan an toan (thoi diem vao khoa lon nhat).
        ///
        /// Tra ve 0 khi khong xac dinh duoc.
        /// </summary>
        internal static long GetMinAllowedLogTime(HIS_TREATMENT treatment, CommonParam param)
        {
            long minLogTime = 0;
            try
            {
                if (treatment == null)
                {
                    return minLogTime;
                }

                if (treatment.IN_TIME > minLogTime)
                {
                    minLogTime = treatment.IN_TIME;
                }

                HIS_DEPARTMENT_TRAN lastDepartmentTran = new HisDepartmentTranGet(param).GetLastByTreatmentId(treatment.ID);
                if (lastDepartmentTran != null
                    && lastDepartmentTran.DEPARTMENT_IN_TIME.HasValue
                    && lastDepartmentTran.DEPARTMENT_IN_TIME.Value > minLogTime)
                {
                    minLogTime = lastDepartmentTran.DEPARTMENT_IN_TIME.Value;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return minLogTime;
        }

        /// <summary>
        /// START_TIME cua cong kham, chua co thi lay INTRUCTION_TIME
        /// </summary>
        private static long GetStartTime(HIS_SERVICE_REQ serviceReq)
        {
            if (serviceReq == null)
            {
                return 0;
            }
            return (serviceReq.START_TIME.HasValue && serviceReq.START_TIME.Value > 0)
                ? serviceReq.START_TIME.Value
                : serviceReq.INTRUCTION_TIME;
        }
    }
}
