using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisHospitalizeReason;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Update.PayslipInfo;
using MOS.MANAGER.HisTreatment.Util;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using Inventec.Common.DateTime;
using MOS.MANAGER.HisTreatment.Util;

namespace MOS.MANAGER.HisTreatment.Update.Emergency
{
    /// <summary>
    /// Chuyen MOT benh nhan luu phong Cap cuu du so gio khai bao sang dien dieu tri Noi tru,
    /// va thu hoi lai khi nguoi dung sua gio tiep don xuong duoi moc (Thong tu 39/BYT).
    /// Benh nhan van thuoc khoa Cap cuu, KHONG qua thu tuc Nhap vien, KHONG can bac si xac nhan.
    ///
    /// Hai moc gio KHAC NHAU, khong duoc gop:
    ///   - Thoi diem dong dien Noi tru co hieu luc = gio tiep don + N gio
    ///   - Moc vao noi tru cua ho so (CLINICAL_IN_TIME) = gio tiep don
    /// Lay moc vao noi tru theo thoi diem cham moc se lam benh nhan ra vien ngay sau do bi tinh
    /// duoi 4 gio noi tru va MAT ngay giuong - dung khoan tien tinh nang nay sinh ra de thu ve.
    /// </summary>
    class HisTreatmentEmergencyInPatient : BusinessBase
    {
        private HisTreatmentUpdate hisTreatmentUpdate;
        private HisPatientTypeAlterCreate hisPatientTypeAlterCreate;
        private HisPatientTypeAlterTruncate hisPatientTypeAlterTruncate;
        private HisSereServUpdatePayslipInfo hisSereServUpdatePayslipInfo;
        private bool isExamMoveSkipped;

        internal HisTreatmentEmergencyInPatient()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentEmergencyInPatient(CommonParam paramEmergency)
            : base(paramEmergency)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.hisPatientTypeAlterCreate = new HisPatientTypeAlterCreate(param);
            this.hisPatientTypeAlterTruncate = new HisPatientTypeAlterTruncate(param);
            this.hisSereServUpdatePayslipInfo = new HisSereServUpdatePayslipInfo(param);
        }

        /// <summary>
        /// Chuyen ho so sang dien Noi tru. Tra ve true ca khi KHONG lam gi (ho so chua du gio,
        /// da chuyen roi, khong phai benh nhan Cap cuu) - chi tra false khi that su loi.
        /// </summary>
        internal bool Apply(HIS_TREATMENT treatment, long requestRoomId)
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled || treatment == null)
                {
                    return true;
                }
                if (!EmergencyInPatientUtil.IsEmergencyTreatment(treatment))
                {
                    return true;
                }
                if (!EmergencyInPatientUtil.IsTreatmentOpen(treatment))
                {
                    return true;
                }
                long value = Inventec.Common.DateTime.Get.Now().Value;
                if (!EmergencyInPatientUtil.IsOverThreshold(treatment, value))
                {
                    return true;
                }
                if (EmergencyInPatientUtil.HasEmergencyPta(treatment.ID, base.param))
                {
                    return ResyncTreatmentTdl(treatment);
                }
                HIS_PATIENT_TYPE_ALTER lastByTreatmentId = new HisPatientTypeAlterGet(base.param).GetLastByTreatmentId(treatment.ID);
                if (lastByTreatmentId == null || lastByTreatmentId.TREATMENT_TYPE_ID != 1)
                {
                    //Da co dong dien Noi tru roi. Khong tao them, nhung van phai doi chieu cot tong hop
                    //tren ho so - no co the da bi luong goi cha ghi de nguoc ve dien Kham.
                    return this.ResyncTreatmentTdl(treatment);
                }
                HIS_PATIENT_TYPE hIS_PATIENT_TYPE = EmergencyInPatientUtil.GetExamPatientType();
                if (hIS_PATIENT_TYPE == null)
                {
                    return true;
                }
                HIS_HOSPITALIZE_REASON hIS_HOSPITALIZE_REASON = ResolveHospitalizeReason();
                if (hIS_HOSPITALIZE_REASON == null)
                {
                    return true;
                }
                long value2 = EmergencyInPatientUtil.GetThresholdTime(treatment).Value;
                HIS_PATIENT_TYPE_ALTER newPta = null;
                if (!CreateEmergencyPta(treatment, value2, requestRoomId, ref newPta))
                {
                    return false;
                }
                if (newPta == null)
                {
                    return true;
                }
                HIS_TREATMENT original = this.ReloadTreatment(treatment);
                if (!UpdateTreatmentInPatientInfo(treatment, hIS_HOSPITALIZE_REASON, original))
                {
                    throw new Exception("Cap nhat moc vao noi tru / ly do vao noi tru that bai. TreatmentId=" + treatment.ID);
                }
                if (!MoveExamToPatientType(treatment, hIS_PATIENT_TYPE, true))
                {
                    throw new Exception("Chuyen doi tuong thanh toan cua dong cong kham that bai. TreatmentId=" + treatment.ID);
                }
                LogSystem.Info("Tu dong chuyen dien Noi tru cho benh nhan luu Cap cuu. TreatmentId=" + treatment.ID + ", SoGioKhaiBao=" + HisTreatmentCFG.EMERGENCY_IN_PATIENT_HOURS + ", GioTiepDon=" + treatment.IN_TIME + ", ThoiDiemChamMoc=" + value2 + ", PatientTypeAlterId=" + newPta.ID + ", DoiTuongCongKhamMoi=" + (this.isExamMoveSkipped ? "(giu nguyen, cong kham da thanh toan)" : hIS_PATIENT_TYPE.PATIENT_TYPE_CODE));
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                RollbackData();
                base.param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Thu hoi dong dien Noi tru do quy tac Cap cuu sinh, hoan nguyen doi tuong thanh toan cua
        /// dong cong kham ve doi tuong cua dong dien Kham lien truoc, xoa moc vao noi tru va ly do.
        /// Dung khi nguoi dung sua gio tiep don lam benh nhan tut xuong duoi moc.
        /// Nguoi goi phai kiem truoc la benh nhan CHUA duoc ke giuong (truong hop da ke giuong chan rieng).
        /// </summary>
        internal bool Revoke(HIS_TREATMENT treatment, long requestRoomId)
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled || treatment == null)
                {
                    return true;
                }

                HIS_PATIENT_TYPE_ALTER emergencyPta = EmergencyInPatientUtil.GetEmergencyPta(treatment.ID, param);
                if (emergencyPta == null)
                {
                    return true;
                }

                //Doi tuong thanh toan truoc khi chuyen = doi tuong cua dong dien Kham lien truoc dong Noi tru
                HIS_PATIENT_TYPE_ALTER previousPta = this.GetPreviousExamPta(treatment.ID, emergencyPta);

                DeletePatientTypeAlterSDO deleteSdo = new DeletePatientTypeAlterSDO();
                deleteSdo.PatientTypeAlterId = emergencyPta.ID;
                deleteSdo.RequestRoomId = requestRoomId;
                deleteSdo.IsDeleteInCode = false;
                if (!this.hisPatientTypeAlterTruncate.Truncate(deleteSdo))
                {
                    throw new Exception("Thu hoi dong dien Noi tru do quy tac Cap cuu sinh that bai. PatientTypeAlterId=" + emergencyPta.ID);
                }

                //Thu hoi dong dien da gan lai cot tong hop tren ho so; lay ban moi truoc khi ghi tiep
                HIS_TREATMENT original = this.ReloadTreatment(treatment);
                if (!this.ClearTreatmentInPatientInfo(treatment, original))
                {
                    throw new Exception("Xoa moc vao noi tru / ly do vao noi tru that bai. TreatmentId=" + treatment.ID);
                }

                //De cuoi cung: nghiep vu doi doi tuong khong hoan tac duoc tu ngoai, cac buoc truoc hoan tac duoc
                if (previousPta != null)
                {
                    HIS_PATIENT_TYPE previousType = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == previousPta.PATIENT_TYPE_ID);
                    if (previousType != null && !this.MoveExamToPatientType(treatment, previousType, false))
                    {
                        throw new Exception("Hoan nguyen doi tuong thanh toan cua dong cong kham that bai. TreatmentId=" + treatment.ID);
                    }
                }
                else
                {
                    LogSystem.Warn("Khong tim thay dong dien Kham lien truoc de hoan nguyen doi tuong cong kham. TreatmentId=" + treatment.ID);
                }

                LogSystem.Info("Thu hoi dien Noi tru do quy tac Cap cuu sinh (gio tiep don xuong duoi moc)."
                    + " TreatmentId=" + treatment.ID + ", PatientTypeAlterId=" + emergencyPta.ID);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Benh nhan truoc va sau khi sua gio tiep don deu tu moc tro len:
        /// giu nguyen dong dien Noi tru, chi cap nhat lai moc vao noi tru theo gio tiep don moi.
        /// </summary>
        /// <summary>
        /// Dong bo lai cot tong hop dien dieu tri tren ho so theo cac dong dien hien co.
        ///
        /// Dong dien Noi tru do quy tac Cap cuu sinh ra nam o bang HIS_PATIENT_TYPE_ALTER, nhung moi man
        /// hinh va bao cao deu doc cot tong hop HIS_TREATMENT.TDL_TREATMENT_TYPE_ID. Luong goi cha (vi du
        /// tiep don) co the cam mot ban HIS_TREATMENT doc tu truoc khi chuyen dien roi ghi de xuong sau do,
        /// lam cot tong hop quay ve dien Kham trong khi dong dien van la Noi tru. Khi do ca he thong van
        /// hieu la dien Kham, ma dieu kien thoat som "da co dong dien Cap cuu" lai khien khong luot quet
        /// nao sua lai duoc nua - ho so ket o trang thai lech vinh vien.
        ///
        /// Du lieu dang dung thi ham nay khong ghi gi.
        /// </summary>
        private bool ResyncTreatmentTdl(HIS_TREATMENT treatment)
        {
            try
            {
                if (treatment.TDL_TREATMENT_TYPE_ID.HasValue
                    && treatment.TDL_TREATMENT_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                {
                    return true;
                }

                List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet(param).GetByTreatmentId(treatment.ID);
                if (ptas == null || ptas.Count == 0)
                {
                    return true;
                }

                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(treatment);
                HisTreatmentUtil.SetTdl(treatment, ptas);

                if (!this.hisTreatmentUpdate.Update(treatment, before))
                {
                    throw new Exception("Dong bo lai dien dieu tri tren ho so that bai. TreatmentId=" + treatment.ID);
                }

                LogSystem.Warn("Ho so da co dong dien Noi tru do luu Cap cuu nhung cot tong hop tren ho so van la"
                    + " dien Kham, da dong bo lai. TreatmentId=" + treatment.ID);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                return false;
            }
        }

        internal bool SyncClinicalInTime(HIS_TREATMENT treatment)
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled || treatment == null)
                {
                    return true;
                }
                if (!EmergencyInPatientUtil.HasEmergencyPta(treatment.ID, param))
                {
                    return true;
                }
                if (treatment.CLINICAL_IN_TIME.HasValue && treatment.CLINICAL_IN_TIME.Value == treatment.IN_TIME)
                {
                    return true;
                }

                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(treatment);
                treatment.CLINICAL_IN_TIME = treatment.IN_TIME;
                if (!this.hisTreatmentUpdate.Update(treatment, before))
                {
                    throw new Exception("Dong bo lai moc vao noi tru theo gio tiep don moi that bai. TreatmentId=" + treatment.ID);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Benh nhan da duoc ke giuong chua. Nghiep vu sua gio tiep don dua vao day de chan.
        /// </summary>
        internal bool HasBed(long treatmentId)
        {
            try
            {
                List<HIS_TREATMENT_BED_ROOM> beds = new HisTreatmentBedRoomGet(param).GetByTreatmentId(treatmentId);
                return beds != null && beds.Count > 0;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                //Khong doc duoc thi coi nhu CO giuong de khong lo xoa nham dien dang tinh tien
                return true;
            }
        }

        /// <summary>
        /// Sinh dong Doi tuong dieu tri dien Noi tru, ke thua toan bo thong tin doi tuong / the BHYT
        /// cua dong dien Kham, giu nguyen luot vao khoa Cap cuu hien hanh.
        /// Vi pham chi muc duy nhat = luong khac da them xong --> bo qua lang le, KHONG bao loi ra man hinh.
        /// </summary>
        private bool CreateEmergencyPta(HIS_TREATMENT treatment, long logTime, long requestRoomId, ref HIS_PATIENT_TYPE_ALTER newPta)
        {
            try
            {
                this.hisPatientTypeAlterCreate.IsCreateByEmergency = true;
                try
                {
                    if (!this.hisPatientTypeAlterCreate.CreateByChangeTreatmentType(
                            treatment.ID,
                            IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU,
                            logTime,
                            requestRoomId,
                            ref newPta))
                    {
                        LogSystem.Warn("Tao dong dien Noi tru cho benh nhan luu Cap cuu that bai. TreatmentId=" + treatment.ID);
                        return false;
                    }
                }
                finally
                {
                    this.hisPatientTypeAlterCreate.IsCreateByEmergency = false;
                }
                return true;
            }
            catch (Exception ex)
            {
                if (IsUniqueViolation(ex))
                {
                    LogSystem.Info("Luong khac da them dong dien Noi tru cho ho so nay truoc. Bo qua. TreatmentId=" + treatment.ID);
                    newPta = null;
                    param.HasException = false;
                    return true;
                }
                throw;
            }
        }

        /// <summary>
        /// Vi pham chi muc duy nhat HIS_PATIENT_TYPE_ALTER_UK2 (ORA-00001)
        /// </summary>
        private static bool IsUniqueViolation(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                if (!string.IsNullOrEmpty(current.Message)
                    && (current.Message.Contains("ORA-00001") || current.Message.ToUpper().Contains("UNIQUE CONSTRAINT")))
                {
                    return true;
                }
                current = current.InnerException;
            }
            return false;
        }

        /// <summary>
        /// Ghi moc vao noi tru = GIO TIEP DON (khong phai thoi diem cham moc) va ly do vao noi tru ma 01
        /// </summary>
        /// <summary>
        /// Tao dong dien da tu doc lai ho so, gan lai cac cot tong hop (dien dieu tri, doi tuong...) va luu.
        /// Doi tuong treatment o day doc tu truoc do nen phai lay lai ban moi, neu khong buoc ghi moc vao noi tru
        /// se de cac cot tong hop ve dien Kham (luot quet sau moi dong bo lai). Chep de len chinh doi tuong
        /// nguoi goi truyen vao de luong sua gio tiep don dung tiep cung thay ban moi.
        /// Tra ve ban ho so truoc khi them/thu hoi dong dien: dung lam ban truoc khi sua de hoan tac tra ho so
        /// ve dung ban goc (hoan tac cua nghiep vu them dong dien chi xoa dong dien, khong tra lai ho so).
        /// </summary>
        private HIS_TREATMENT ReloadTreatment(HIS_TREATMENT treatment)
        {
            HIS_TREATMENT fresh = new HisTreatmentGet().GetById(treatment.ID);
            if (fresh == null)
            {
                throw new Exception("Khong doc lai duoc ho so sau khi them/thu hoi dong dien Noi tru. TreatmentId=" + treatment.ID);
            }
            Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
            HIS_TREATMENT original = Mapper.Map<HIS_TREATMENT>(treatment);
            Mapper.Map<HIS_TREATMENT, HIS_TREATMENT>(fresh, treatment);
            return original;
        }

        private bool UpdateTreatmentInPatientInfo(HIS_TREATMENT treatment, HIS_HOSPITALIZE_REASON reason, HIS_TREATMENT before)
        {
            treatment.CLINICAL_IN_TIME = treatment.IN_TIME;
            treatment.HOSPITALIZE_REASON_CODE = reason.HOSPITALIZE_REASON_CODE;
            treatment.HOSPITALIZE_REASON_NAME = reason.HOSPITALIZE_REASON_NAME;
            return this.hisTreatmentUpdate.Update(treatment, before);
        }

        private bool ClearTreatmentInPatientInfo(HIS_TREATMENT treatment, HIS_TREATMENT before)
        {
            treatment.CLINICAL_IN_TIME = null;
            treatment.HOSPITALIZE_REASON_CODE = null;
            treatment.HOSPITALIZE_REASON_NAME = null;
            return this.hisTreatmentUpdate.Update(treatment, before);
        }

        /// <summary>
        /// Doi doi tuong thanh toan cua dong cong kham chinh, dung co che ma man Bang ke dang dung
        /// khi nguoi dung doi doi tuong thu cong (ke ca viec tinh lai gia theo doi tuong moi).
        /// </summary>
        /// <param name="isSkipIfPaid">true: cong kham da thanh toan thi bo qua (chi ghi canh bao) de van chuyen dien duoc;
        /// false: de nghiep vu doi doi tuong tu chan va bao loi (luong co nguoi dung thao tac)</param>
        private bool MoveExamToPatientType(HIS_TREATMENT treatment, HIS_PATIENT_TYPE patientType, bool isSkipIfPaid)
        {
            this.isExamMoveSkipped = false;
            List<HIS_SERE_SERV> sereServs = new HisSereServGet(param).GetByTreatmentId(treatment.ID);
            if (sereServs == null || sereServs.Count == 0)
            {
                return true;
            }

            List<HIS_SERE_SERV> exams = sereServs
                .Where(o => o.TDL_IS_MAIN_EXAM == Constant.IS_TRUE && o.PATIENT_TYPE_ID != patientType.ID)
                .ToList();
            if (exams.Count == 0)
            {
                return true;
            }

            //Cong kham da thanh toan truoc moc: nghiep vu doi doi tuong se chan, lam ca luot chuyen dien bi hoan lai
            //va tien trinh nen thu lai moi phut khong bao gio xong. Van chuyen dien, de thu ngan huy thanh toan roi doi tay.
            if (isSkipIfPaid && this.IsPaid(exams))
            {
                LogSystem.Warn("Cong kham chinh da thanh toan truoc khi chuyen dien Noi tru, bo qua doi doi tuong thanh toan cong kham."
                    + " Can huy thanh toan roi doi doi tuong cong kham sang " + patientType.PATIENT_TYPE_CODE + " thu cong."
                    + " TreatmentId=" + treatment.ID + ", SereServIds=" + string.Join(",", exams.Select(o => o.ID)));
                this.isExamMoveSkipped = true;
                return true;
            }

            foreach (HIS_SERE_SERV exam in exams)
            {
                exam.PATIENT_TYPE_ID = patientType.ID;
                //Doi tuong phu thu trung doi tuong moi (vd kham chuyen khoa BHYT + phu thu Dich vu) thi bo phu thu:
                //benh nhan tra tron gia theo doi tuong moi; giu phu thu se bi HisSereServSetPrice chan
                //(HisSereServ_DoiTuongPhuThuKhongDuocTrungVoiDoiTuongThanhToan)
                if (exam.PRIMARY_PATIENT_TYPE_ID.HasValue && exam.PRIMARY_PATIENT_TYPE_ID.Value == patientType.ID)
                {
                    exam.PRIMARY_PATIENT_TYPE_ID = null;
                }
            }

            HisSereServPayslipSDO sdo = new HisSereServPayslipSDO();
            sdo.TreatmentId = treatment.ID;
            sdo.SereServs = exams;
            sdo.Field = UpdateField.PATIENT_TYPE_ID;

            List<HIS_SERE_SERV> resultData = null;
            return this.hisSereServUpdatePayslipInfo.Run(sdo, ref resultData);
        }

        /// <summary>
        /// Cong kham co vuong dieu kien da thu tien ma nghiep vu doi doi tuong (HisSereServUpdatePayslipInfo) kiem hay khong:
        /// hoa don, hoa don dien tu, cong no; tam ung chi tinh khi bat MOS.HIS_SERVICE_REQ.DO_NOT_ALLOW_TO_EDIT_IF_PAID.
        /// </summary>
        private bool IsPaid(List<HIS_SERE_SERV> exams)
        {
            //CommonParam rieng: chi can ket qua, khong day thong bao loi vao tien trinh nen
            HisSereServCheck checker = new HisSereServCheck(new CommonParam());
            bool noPaid = checker.HasNoBill(exams) && checker.HasNoInvoice(exams) && checker.HasNoDebt(exams);
            if (noPaid && HisServiceReqCFG.DO_NOT_ALLOW_TO_EDIT_IF_PAID)
            {
                noPaid = checker.HasNoDeposit(exams.Select(o => o.ID).ToList(), true);
            }
            return !noPaid;
        }

        private HIS_HOSPITALIZE_REASON ResolveHospitalizeReason()
        {
            HIS_HOSPITALIZE_REASON reason = new HisHospitalizeReasonGet(param).GetByCode(EmergencyInPatientUtil.HOSPITALIZE_REASON_CODE);
            if (reason == null)
            {
                LogSystem.Warn("Danh muc Ly do vao noi tru chua khai ma " + EmergencyInPatientUtil.HOSPITALIZE_REASON_CODE
                    + ", bo qua xu ly chuyen dien Cap cuu");
            }
            return reason;
        }

        /// <summary>
        /// Dong dien Kham ngay truoc dong Noi tru do quy tac Cap cuu sinh.
        /// Day la nguon de hoan nguyen doi tuong cong kham, khong phai them cot luu gia tri cu.
        /// </summary>
        private HIS_PATIENT_TYPE_ALTER GetPreviousExamPta(long treatmentId, HIS_PATIENT_TYPE_ALTER emergencyPta)
        {
            List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet(param).GetByTreatmentId(treatmentId);
            if (ptas == null || ptas.Count == 0)
            {
                return null;
            }
            return ptas
                .Where(o => o.ID != emergencyPta.ID
                    && o.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                    && o.LOG_TIME <= emergencyPta.LOG_TIME)
                .OrderByDescending(o => o.LOG_TIME)
                .ThenByDescending(o => o.ID)
                .FirstOrDefault();
        }

        /// <summary>
        /// BusinessBase khong co RollbackData, tu goi rollback cua cac processor con
        /// </summary>
        internal void RollbackData()
        {
            try
            {
                //Hoan tac nguoc thu tu da ghi: ho so truoc (tra ve ban doc truoc khi them/thu hoi dong dien), roi den dong dien
                if (this.hisTreatmentUpdate != null)
                {
                    this.hisTreatmentUpdate.RollbackData();
                }
                if (this.hisPatientTypeAlterTruncate != null)
                {
                    this.hisPatientTypeAlterTruncate.RollbackData();
                }
                if (this.hisPatientTypeAlterCreate != null)
                {
                    this.hisPatientTypeAlterCreate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
        private bool ResyncTreatmentTdl(HIS_TREATMENT treatment)
        {
            try
            {
                if (treatment.TDL_TREATMENT_TYPE_ID.HasValue && treatment.TDL_TREATMENT_TYPE_ID.Value == 3)
                {
                    return true;
                }
                List<HIS_PATIENT_TYPE_ALTER> byTreatmentId = new HisPatientTypeAlterGet(base.param).GetByTreatmentId(treatment.ID);
                if (byTreatmentId == null || byTreatmentId.Count == 0)
                {
                    return true;
                }
                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                HIS_TREATMENT beforeUpdate = Mapper.Map<HIS_TREATMENT>(treatment);
                HisTreatmentUtil.SetTdl(treatment, byTreatmentId);
                if (!hisTreatmentUpdate.Update(treatment, beforeUpdate))
                {
                    throw new Exception("Dong bo lai dien dieu tri tren ho so that bai. TreatmentId=" + treatment.ID);
                }
                LogSystem.Warn("Ho so da co dong dien Noi tru do luu Cap cuu nhung cot tong hop tren ho so van la dien Kham, da dong bo lai. TreatmentId=" + treatment.ID);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                RollbackData();
                base.param.HasException = true;
                return false;
            }
        }

    }
}
