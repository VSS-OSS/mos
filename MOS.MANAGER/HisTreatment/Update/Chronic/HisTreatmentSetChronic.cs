using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Update.Chronic
{
    /// <summary>
    /// Danh dau / bo danh dau "man tinh" cho dot dieu tri ngay khi nguoi dung tich checkbox
    /// tai giao dien ket thuc dieu tri. Khi danh dau man tinh thi dong thoi chuyen dien dieu tri
    /// sang "Dieu tri ngoai tru" de quy tac sinh MA_LOAI_KCB cua XML1 QD130 tu cho 05/08.
    /// Bo tich thi thu hoi lai ban ghi dien dieu tri da sinh.
    /// </summary>
    class HisTreatmentSetChronic : BusinessBase
    {
        private HisTreatmentUpdate hisTreatmentUpdate;
        private HisPatientTypeAlterCreate hisPatientTypeAlterCreate;
        private HisPatientTypeAlterTruncate hisPatientTypeAlterTruncate;

        internal HisTreatmentSetChronic()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentSetChronic(CommonParam paramSetChronic)
            : base(paramSetChronic)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.hisPatientTypeAlterCreate = new HisPatientTypeAlterCreate(param);
            this.hisPatientTypeAlterTruncate = new HisPatientTypeAlterTruncate(param);
        }

        internal bool Run(HisTreatmentSetChronicSDO data, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                //Dat dau tien: vien khong bat cau hinh thi thoat ngay, khong phat sinh overhead
                if (!HisTreatmentCFG.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION)
                {
                    LogSystem.Warn("Cau hinh MOS.HIS_TREATMENT.FINISH.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION dang TAT, bo qua xu ly danh dau man tinh. TreatmentId=" + (data != null ? data.TreatmentId : 0));
                    return false;
                }

                if (data == null)
                {
                    return false;
                }

                bool valid = true;
                HIS_TREATMENT treatment = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && checker.IsUnLock(data.TreatmentId, ref treatment);
                valid = valid && IsNotNull(treatment);
                valid = valid && checker.IsUnTemporaryLock(treatment);
                valid = valid && checker.IsUnpause(treatment);
                valid = valid && checker.IsUnLockHein(treatment);
                if (!valid)
                {
                    return false;
                }

                if (data.IsChronic)
                {
                    result = this.SetChronic(treatment, this.ResolveOutPatientLogTime(treatment, data), data.RequestRoomId);
                }
                else
                {
                    result = this.UnsetChronic(treatment, data.RequestRoomId);
                }

                if (!result)
                {
                    this.RollbackData();
                    return false;
                }

                resultData = new HisTreatmentGet().GetById(data.TreatmentId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Thoi diem cua dong dien dieu tri "Dieu tri ngoai tru", thu tu uu tien:
        ///   1. Thoi diem bat dau cong kham (HIS_SERVICE_REQ.START_TIME / INTRUCTION_TIME)
        ///   2. Gia tri frontend gui len (o "Thoi gian ra" tren form)
        ///   3. Thoi diem he thong
        /// Xem ChronicOutPatientTimeUtil de biet ly do nghiep vu cua thu tu nay.
        /// </summary>
        private long ResolveOutPatientLogTime(HIS_TREATMENT treatment, HisTreatmentSetChronicSDO data)
        {
            long fallbackLogTime = (data.LogTime.HasValue && data.LogTime.Value > 0)
                ? data.LogTime.Value
                : Inventec.Common.DateTime.Get.Now().Value;

            Nullable<long> examStartTime = ChronicOutPatientTimeUtil.GetExamStartTime(treatment.ID, param);
            if (!examStartTime.HasValue || examStartTime.Value <= 0)
            {
                LogSystem.Warn("Khong xac dinh duoc thoi diem bat dau cong kham, dung phuong an du phong. TreatmentId=" + treatment.ID);
                return fallbackLogTime;
            }

            //Chan duoi: khong duoc nho hon thoi gian vao vien / thoi gian vao khoa, neu khong
            //HisPatientTypeAlterCreate se tu choi tao ban ghi. Xay ra voi ho so da chuyen khoa:
            //cong kham bat dau tu luc tiep don, con khoa hien tai thi vao sau nhieu ngay.
            long minLogTime = ChronicOutPatientTimeUtil.GetMinAllowedLogTime(treatment, param);
            if (examStartTime.Value < minLogTime)
            {
                LogSystem.Warn("Thoi diem bat dau cong kham nho hon thoi gian vao vien/vao khoa, dung phuong an du phong."
                    + " TreatmentId=" + treatment.ID
                    + ", ExamStartTime=" + examStartTime.Value
                    + ", MinLogTime=" + minLogTime
                    + ", FallbackLogTime=" + fallbackLogTime);
                return fallbackLogTime;
            }

            //Canh bao du lieu bat thuong: cong kham bat dau sau ca thoi gian ra tren form.
            //Van lay thoi diem bat dau cong kham de khong che lap du lieu sai.
            if (data.LogTime.HasValue && data.LogTime.Value > 0 && examStartTime.Value > data.LogTime.Value)
            {
                LogSystem.Warn("Thoi diem bat dau cong kham lon hon thoi gian ra tren form. TreatmentId=" + treatment.ID
                    + ", ExamStartTime=" + examStartTime.Value + ", LogTime=" + data.LogTime.Value);
            }
            return examStartTime.Value;
        }

        /// <summary>
        /// Ghi co IS_CHRONIC va sinh ban ghi dien dieu tri ngoai tru (neu chua phai ngoai tru)
        /// </summary>
        private bool SetChronic(HIS_TREATMENT treatment, long logTime, long requestRoomId)
        {
            bool result = false;
            try
            {
                if (treatment.IS_CHRONIC != Constant.IS_TRUE)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(treatment);
                    treatment.IS_CHRONIC = Constant.IS_TRUE;
                    if (!this.hisTreatmentUpdate.Update(treatment, before))
                    {
                        throw new Exception("Cap nhat co man tinh cho ho so dieu tri that bai. TreatmentId=" + treatment.ID);
                    }
                }

                HIS_PATIENT_TYPE_ALTER lastPta = new HisPatientTypeAlterGet(param).GetLastByTreatmentId(treatment.ID);

                //CHI sinh dong dien dieu tri ngoai tru cho dot dieu tri dien "Kham".
                //Dot noi tru / ban ngay van duoc ghi co man tinh nhung KHONG doi dien dieu tri,
                //vi doi se sai dien dieu tri va sai MA_LOAI_KCB khi xuat XML BHYT.
                if (lastPta != null
                    && lastPta.TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                    && lastPta.TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU)
                {
                    LogSystem.Info("Chi ghi co man tinh, khong sinh dien dieu tri ngoai tru vi dien dieu tri hien tai khong phai \"Kham\"."
                        + " TreatmentId=" + treatment.ID + ", TREATMENT_TYPE_ID=" + lastPta.TREATMENT_TYPE_ID);
                    return true;
                }

                if (lastPta != null && lastPta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU)
                {
                    //Dong ngoai tru KHONG do man tinh sinh (vd benh nhan duoc cho vao dieu tri ngoai tru that)
                    //--> chi ghi co, khong xoa / sinh lai, khong doi moc gio cua dong that
                    if (lastPta.IS_CREATED_BY_CHRONIC != Constant.IS_TRUE)
                    {
                        LogSystem.Info("Chi ghi co man tinh, giu nguyen dong dieu tri ngoai tru khong do man tinh sinh. TreatmentId=" + treatment.ID + ", PatientTypeAlterId=" + lastPta.ID);
                        return true;
                    }

                    //Da la dien dieu tri ngoai tru va dung thoi diem, khong sinh trung ban ghi
                    if (lastPta.LOG_TIME == logTime)
                    {
                        return true;
                    }

                    //Nguoi dung sua lai "Thoi gian ra" sau khi da tich man tinh --> dong bo lai
                    //LOG_TIME bang cach thu hoi ban ghi cu roi tao lai, de CLINICAL_IN_TIME
                    //khong vuot qua OUT_TIME. KHONG dung UnsetChronic vi no bo luon co IS_CHRONIC.
                    LogSystem.Info("Dong bo lai thoi diem dien dieu tri ngoai tru. TreatmentId=" + treatment.ID
                        + ", LOG_TIME cu=" + lastPta.LOG_TIME + ", LOG_TIME moi=" + logTime);
                    if (!this.RemoveOutPatientPta(treatment, requestRoomId))
                    {
                        throw new Exception("Thu hoi dien dieu tri ngoai tru de dong bo thoi diem that bai. TreatmentId=" + treatment.ID);
                    }
                }

                HIS_PATIENT_TYPE_ALTER newPta = null;
                bool created = false;
                this.hisPatientTypeAlterCreate.IsCreateByChronic = true;
                try
                {
                    created = this.hisPatientTypeAlterCreate.CreateByChangeTreatmentType(treatment.ID, IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU, logTime, requestRoomId, ref newPta);
                }
                finally
                {
                    this.hisPatientTypeAlterCreate.IsCreateByChronic = false;
                }
                if (!created)
                {
                    throw new Exception("Tao thong tin dien dieu tri ngoai tru moi that bai. TreatmentId=" + treatment.ID);
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Bo co IS_CHRONIC va thu hoi ban ghi dien dieu tri ngoai tru da sinh truoc do
        /// </summary>
        private bool UnsetChronic(HIS_TREATMENT treatment, long requestRoomId)
        {
            bool result = false;
            try
            {
                if (treatment.IS_CHRONIC == Constant.IS_TRUE)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(treatment);
                    treatment.IS_CHRONIC = null;
                    if (!this.hisTreatmentUpdate.Update(treatment, before))
                    {
                        throw new Exception("Bo co man tinh cho ho so dieu tri that bai. TreatmentId=" + treatment.ID);
                    }
                }

                result = this.RemoveOutPatientPta(treatment, requestRoomId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Thu hoi ban ghi dien dieu tri "Dieu tri ngoai tru" do thao tac danh dau man tinh sinh ra.
        /// KHONG doi co IS_CHRONIC --> dung duoc cho ca 2 truong hop:
        ///   - bo tich checkbox (UnsetChronic da bo co truoc do)
        ///   - dong bo lai LOG_TIME khi nguoi dung sua "Thoi gian ra"
        /// </summary>
        private bool RemoveOutPatientPta(HIS_TREATMENT treatment, long requestRoomId)
        {
            bool result = false;
            try
            {
                List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet(param).GetByTreatmentId(treatment.ID);
                if (ptas == null || ptas.Count <= 1)
                {
                    //Khong xoa ban ghi dien dieu tri cuoi cung con lai
                    return true;
                }

                List<HIS_PATIENT_TYPE_ALTER> ordered = ptas.OrderByDescending(o => o.LOG_TIME).ThenByDescending(o => o.ID).ToList();
                HIS_PATIENT_TYPE_ALTER lastPta = ordered[0];

                //Chi thu hoi khi ban ghi cuoi la ngoai tru CO DAU do man tinh sinh (IS_CREATED_BY_CHRONIC).
                //Truoc day doan theo "ban ghi truoc khong phai ngoai tru" nen xoa nham dong ngoai tru that
                //(benh nhan Kham -> cho vao dieu tri ngoai tru).
                if (lastPta.TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                    || lastPta.IS_CREATED_BY_CHRONIC != Constant.IS_TRUE)
                {
                    LogSystem.Info("Khong thu hoi dien dieu tri khi bo danh dau man tinh vi ban ghi cuoi khong do thao tac man tinh sinh ra. TreatmentId=" + treatment.ID);
                    return true;
                }

                DeletePatientTypeAlterSDO deleteSdo = new DeletePatientTypeAlterSDO();
                deleteSdo.PatientTypeAlterId = lastPta.ID;
                deleteSdo.RequestRoomId = requestRoomId;
                deleteSdo.IsDeleteInCode = false;
                if (!this.hisPatientTypeAlterTruncate.Truncate(deleteSdo))
                {
                    throw new Exception("Thu hoi thong tin dien dieu tri ngoai tru that bai. PatientTypeAlterId=" + lastPta.ID);
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// BusinessBase khong co RollbackData, tu goi rollback cua cac processor con
        /// </summary>
        private void RollbackData()
        {
            try
            {
                if (this.hisTreatmentUpdate != null)
                {
                    this.hisTreatmentUpdate.RollbackData();
                }
                if (this.hisPatientTypeAlterCreate != null)
                {
                    this.hisPatientTypeAlterCreate.RollbackData();
                }
                if (this.hisPatientTypeAlterTruncate != null)
                {
                    this.hisPatientTypeAlterTruncate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
