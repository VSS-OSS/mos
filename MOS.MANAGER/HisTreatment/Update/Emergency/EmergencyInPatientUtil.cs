using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Update.Emergency
{
    /// <summary>
    /// Tien ich dung chung cho quy tac "benh nhan luu phong Cap cuu tu N gio thi chuyen sang dien
    /// dieu tri Noi tru" (Thong tu 39/BYT). Tach rieng de tien trinh chay nen va lop kiem tra tai cho
    /// dung chung MOT bo dieu kien, tranh hai noi lech nhau.
    /// Vien khong khai so gio thi moi ham o day deu thoat ngay, khong phat sinh truy van nao.
    /// </summary>
    internal class EmergencyInPatientUtil
    {
        /// <summary>
        /// Ma ly do vao noi tru ap cho benh nhan chuyen dien tai Cap cuu ("Nhap vien dieu tri noi tru")
        /// </summary>
        internal const string HOSPITALIZE_REASON_CODE = "01";

        internal static bool IsEnabled
        {
            get { return HisTreatmentCFG.EMERGENCY_IN_PATIENT_HOURS > 0; }
        }

        /// <summary>
        /// Danh sach phong co danh dau Cap cuu trong danh muc Phong thuc hien.
        /// Doc tu bo nho dem cau hinh nen khong phat sinh truy van moi luot quet.
        /// </summary>
        internal static List<long> GetEmergencyRoomIds()
        {
            try
            {
                return HisExecuteRoomCFG.DATA
                    .Where(o => o.IS_EMERGENCY == Constant.IS_TRUE)
                    .Select(o => o.ROOM_ID)
                    .Distinct()
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return new List<long>();
            }
        }

        /// <summary>
        /// Benh nhan co duoc tiep don vao phong Cap cuu hay khong.
        /// Lay theo cot luu du "phong kham dau tien" tren ho so dieu tri nen khong phai noi bang.
        /// </summary>
        internal static bool IsEmergencyTreatment(HIS_TREATMENT treatment)
        {
            if (treatment == null || !treatment.TDL_FIRST_EXAM_ROOM_ID.HasValue)
            {
                return false;
            }
            return GetEmergencyRoomIds().Contains(treatment.TDL_FIRST_EXAM_ROOM_ID.Value);
        }

        /// <summary>
        /// Thoi diem cham moc = gio tiep don + so gio da khai bao.
        /// Day la thoi diem dong dien Noi tru CO HIEU LUC (quy tac 23), khong phai luc may phat hien,
        /// nen do tre cua tien trinh chay nen khong lam lech du lieu.
        /// </summary>
        internal static Nullable<long> GetThresholdTime(HIS_TREATMENT treatment)
        {
            try
            {
                if (treatment == null || !IsEnabled)
                {
                    return null;
                }
                DateTime? inTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.IN_TIME);
                if (!inTime.HasValue)
                {
                    return null;
                }
                return Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(
                    inTime.Value.AddHours(HisTreatmentCFG.EMERGENCY_IN_PATIENT_HOURS));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Benh nhan da luu du so gio khai bao tinh den thoi diem now hay chua
        /// </summary>
        internal static bool IsOverThreshold(HIS_TREATMENT treatment, long now)
        {
            Nullable<long> threshold = GetThresholdTime(treatment);
            return threshold.HasValue && threshold.Value <= now;
        }

        /// <summary>
        /// Nhu tren nhung tinh theo MOT gio tiep don cu the. Dung khi can thu truoc ket qua voi
        /// gio tiep don MOI ma nguoi dung dang sua, truoc khi ghi xuong ho so.
        /// </summary>
        internal static bool IsOverThreshold(long inTime, long now)
        {
            try
            {
                if (!IsEnabled)
                {
                    return false;
                }
                DateTime? inDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(inTime);
                if (!inDate.HasValue)
                {
                    return false;
                }
                Nullable<long> threshold = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(
                    inDate.Value.AddHours(HisTreatmentCFG.EMERGENCY_IN_PATIENT_HOURS));
                return threshold.HasValue && threshold.Value <= now;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Dong Doi tuong dieu tri do quy tac Cap cuu sinh ra cua luot dieu tri (neu co).
        /// Chi mot dong duy nhat nho chi muc duy nhat HIS_PATIENT_TYPE_ALTER_UK2.
        /// </summary>
        internal static HIS_PATIENT_TYPE_ALTER GetEmergencyPta(long treatmentId, CommonParam param)
        {
            try
            {
                List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet(param).GetByTreatmentId(treatmentId);
                if (ptas == null || ptas.Count == 0)
                {
                    return null;
                }
                return ptas.FirstOrDefault(o => o.IS_CREATED_BY_EMERGENCY == Constant.IS_TRUE);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Ho so da co dong dien do quy tac Cap cuu sinh chua.
        /// Dung lam dieu kien thoat som o cac luong goi lai nghiep vu nay.
        /// </summary>
        internal static bool HasEmergencyPta(long treatmentId, CommonParam param)
        {
            return GetEmergencyPta(treatmentId, param) != null;
        }

        /// <summary>
        /// Doi tuong thanh toan ap cho dong cong kham chinh khi chuyen dien, lay theo ma vien khai trong cau hinh.
        /// Phan mem KHONG hardcode ma nao - danh muc hoan toan do tung vien khai.
        /// </summary>
        internal static HIS_PATIENT_TYPE GetExamPatientType()
        {
            string code = HisTreatmentCFG.EMERGENCY_EXAM_PATIENT_TYPE_CODE;
            if (string.IsNullOrWhiteSpace(code))
            {
                LogSystem.Warn("Chua khai cau hinh MOS.HIS_TREATMENT.EMERGENCY_EXAM_PATIENT_TYPE_CODE, bo qua xu ly chuyen dien Cap cuu");
                return null;
            }

            HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.PATIENT_TYPE_CODE == code.Trim());
            if (patientType == null)
            {
                LogSystem.Warn("Khong tim thay doi tuong thanh toan theo ma da khai trong cau hinh. Ma=" + code);
            }
            return patientType;
        }

        /// <summary>
        /// Doi tuong thanh toan bat buoc cho dong cong kham chinh cua ho so da chuyen dien theo quy tac Cap cuu.
        /// Tra ve null khi khong ap dung: quy tac dang tat, khong phai cong kham chinh, hoac ho so chua co dong dien do quy tac sinh.
        /// Truyen san danh sach dong doi tuong dieu tri cua ho so de khong phat sinh them truy van.
        /// </summary>
        internal static HIS_PATIENT_TYPE GetForcedExamPatientType(bool isMainExam, List<HIS_PATIENT_TYPE_ALTER> ptas)
        {
            if (!IsEnabled || !isMainExam || ptas == null || !ptas.Exists(o => o.IS_CREATED_BY_EMERGENCY == Constant.IS_TRUE))
            {
                return null;
            }
            return GetExamPatientType();
        }

        /// <summary>
        /// Ho so con dang mo va chua bi khoa, du dieu kien de chuyen dien
        /// </summary>
        internal static bool IsTreatmentOpen(HIS_TREATMENT treatment)
        {
            return treatment != null
                && !treatment.OUT_TIME.HasValue
                && treatment.IS_PAUSE != Constant.IS_TRUE
                && treatment.IS_LOCK_FEE != Constant.IS_TRUE
                && treatment.IS_LOCK_HEIN != Constant.IS_TRUE;
        }
    }
}
