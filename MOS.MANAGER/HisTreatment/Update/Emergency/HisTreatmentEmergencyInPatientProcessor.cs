using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Update.Emergency
{
    /// <summary>
    /// Hai cach de benh nhan luu Cap cuu du gio duoc chuyen sang dien Noi tru:
    ///   1. Run()    - tien trinh chay nen quet theo chu ky (mac dinh 60 giay)
    ///   2. Ensure() - lop kiem tra TAI CHO, goi o dau cac luong co lam viec voi tien hoac
    ///                 sinh du lieu gui ra ngoai, de so tien luon dung ngay tai thoi diem duoc dung
    ///                 ma khong phai cho het chu ky quet.
    /// Vien khong khai so gio thi ca hai deu thoat ngay, khong phat sinh truy van nao.
    /// </summary>
    public class HisTreatmentEmergencyInPatientProcessor : BusinessBase
    {
        private static bool IS_RUNNING = false;

        /// <summary>
        /// So ho so xu ly toi da moi luot quet. Phan du de luot sau, tranh mot luot keo dai
        /// chan luot ke tiep. Tap du lieu that te rat nho (vai ho so, thuong la khong co).
        /// </summary>
        private const int MAX_TREATMENT_PER_TURN = 200;

        /// <summary>
        /// So ho so LECH (da co dong dien Noi tru nhung cot tong hop con la dien Kham) duoc dong bo lai
        /// moi luot. Ngan sach RIENG, nho hon han ngan sach chuyen dien: neu gop chung mot ngan sach,
        /// mot dong ho so lech ma dong bo lai khong thanh (vi bat ky ly do gi) se chiem het cho moi luot
        /// va ho so moi khong bao gio den luot - dung cai 'ket vinh vien' ma buoc nay sinh ra de sua.
        /// </summary>
        private const int MAX_RESYNC_PER_TURN = 20;

        public static void Run()
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled)
                {
                    LogSystem.Debug("Chua khai cau hinh MOS.HIS_TREATMENT.EMERGENCY_IN_PATIENT_HOURS, khong chay tien trinh chuyen dien Cap cuu");
                    return;
                }

                if (IS_RUNNING)
                {
                    LogSystem.Debug("Tien trinh chuyen dien Cap cuu dang chay, khong cho phep khoi tao luot moi");
                    return;
                }

                IS_RUNNING = true;
                try
                {
                    ProcessOneTurn();
                }
                finally
                {
                    IS_RUNNING = false;
                }
            }
            catch (Exception ex)
            {
                IS_RUNNING = false;
                LogSystem.Error(ex);
            }
        }

        private static void ProcessOneTurn()
        {
            List<long> emergencyRoomIds = EmergencyInPatientUtil.GetEmergencyRoomIds();
            if (emergencyRoomIds == null || emergencyRoomIds.Count == 0)
            {
                LogSystem.Debug("Danh muc Phong thuc hien chua co phong nao danh dau Cap cuu, bo qua luot quet");
                return;
            }

            long now = Inventec.Common.DateTime.Get.Now().Value;
            DateTime? nowDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(now);
            if (!nowDate.HasValue)
            {
                return;
            }
            //Chi lay ho so da qua moc gio: gio tiep don <= bay gio - so gio da khai
            Nullable<long> maxInTime = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(
                nowDate.Value.AddHours(-HisTreatmentCFG.EMERGENCY_IN_PATIENT_HOURS));
            if (!maxInTime.HasValue)
            {
                return;
            }

            HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
            filter.TDL_FIRST_EXAM_ROOM_IDs = emergencyRoomIds;
            filter.IN_TIME_TO = maxInTime.Value;
            filter.IS_OUT = false;
            filter.IS_PAUSE = false;
            filter.IS_LOCK_FEE = false;
            filter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM;

            List<HIS_TREATMENT> treatments = new HisTreatmentGet().Get(filter);
            if (treatments == null || treatments.Count == 0)
            {
                return;
            }

            //Chia hai nhom viec, KHONG gop ngan sach:
            //  - Chua co dong dien Cap cuu: ho so can CHUYEN DIEN. Day la viec chinh, uu tien tuyet doi.
            //  - Da co dong dien Cap cuu nhung bo loc tren van lay ra (tuc cot tong hop con la dien Kham):
            //    ho so bi LECH du lieu, can dong bo lai cot tong hop.
            //Ho so da chuyen dien dung thi bo loc TDL_TREATMENT_TYPE_ID da loai tu truoc, khong vao day.
            CommonParam checkParam = new CommonParam();
            List<HIS_TREATMENT> needConvert = new List<HIS_TREATMENT>();
            List<HIS_TREATMENT> needResync = new List<HIS_TREATMENT>();
            foreach (HIS_TREATMENT treatment in treatments)
            {
                if (needConvert.Count >= MAX_TREATMENT_PER_TURN && needResync.Count >= MAX_RESYNC_PER_TURN)
                {
                    break;
                }
                if (EmergencyInPatientUtil.HasEmergencyPta(treatment.ID, checkParam))
                {
                    if (needResync.Count < MAX_RESYNC_PER_TURN)
                    {
                        needResync.Add(treatment);
                    }
                }
                else if (needConvert.Count < MAX_TREATMENT_PER_TURN)
                {
                    needConvert.Add(treatment);
                }
            }

            treatments = needConvert.Concat(needResync).ToList();
            if (treatments.Count == 0)
            {
                return;
            }

            LogSystem.Info(string.Format("Tien trinh chuyen dien Cap cuu: {0} ho so can chuyen dien,"
                + " {1} ho so can dong bo lai cot tong hop", needConvert.Count, needResync.Count));

            foreach (HIS_TREATMENT treatment in treatments)
            {
                //Loi o mot ho so chi hoan tac ho so do, cac ho so con lai van duoc xu ly
                try
                {
                    CommonParam param = new CommonParam();
                    long requestRoomId = treatment.TDL_FIRST_EXAM_ROOM_ID.HasValue ? treatment.TDL_FIRST_EXAM_ROOM_ID.Value : 0;
                    HisTreatmentEmergencyInPatient processor = new HisTreatmentEmergencyInPatient(param);
                    if (!processor.Apply(treatment, requestRoomId))
                    {
                        LogSystem.Warn("Chuyen dien Noi tru cho benh nhan luu Cap cuu that bai. TreatmentId=" + treatment.ID);
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error("Loi khi chuyen dien Noi tru. TreatmentId=" + treatment.ID, ex);
                }
            }
        }

        /// <summary>
        /// Lop kiem tra TAI CHO cho MOT ho so. Goi o dau luong truoc khi luong do doc hoac chot so tien.
        /// Thoat som theo thu tu re tien dan: chua khai cau hinh -> khong phai benh nhan Cap cuu.
        /// Ho so da co dong dien Noi tru thi VAN goi Apply, vi con phai doi chieu xem cot tong hop
        /// tren ho so da dung chua.
        /// Khong bao gio nem exception ra ngoai: luong goc khong duoc hong vi buoc ra soat nay.
        /// </summary>
        public static void Ensure(long treatmentId)
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled || treatmentId <= 0)
                {
                    return;
                }

                CommonParam param = new CommonParam();
                HIS_TREATMENT treatment = new HisTreatmentGet().GetById(treatmentId);
                if (treatment == null || !EmergencyInPatientUtil.IsEmergencyTreatment(treatment))
                {
                    return;
                }

                long requestRoomId = treatment.TDL_FIRST_EXAM_ROOM_ID.HasValue ? treatment.TDL_FIRST_EXAM_ROOM_ID.Value : 0;
                new HisTreatmentEmergencyInPatient(param).Apply(treatment, requestRoomId);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Loi khi ra soat moc gio luu Cap cuu tai cho. TreatmentId=" + treatmentId, ex);
            }
        }

        /// <summary>
        /// Ra soat tai cho cho mot lo ho so (dung cho luong xuat du lieu XML hang loat)
        /// </summary>
        public static void Ensure(List<long> treatmentIds)
        {
            if (!EmergencyInPatientUtil.IsEnabled || treatmentIds == null || treatmentIds.Count == 0)
            {
                return;
            }
            foreach (long treatmentId in treatmentIds.Distinct())
            {
                Ensure(treatmentId);
            }
        }
    }
}
