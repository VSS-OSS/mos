using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using Inventec.Common.DateTime;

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
            long value = Inventec.Common.DateTime.Get.Now().Value;
            DateTime? dateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(value);
            if (!dateTime.HasValue)
            {
                return;
            }
            long? num = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(dateTime.Value.AddHours(-HisTreatmentCFG.EMERGENCY_IN_PATIENT_HOURS));
            if (!num.HasValue)
            {
                return;
            }
            HisTreatmentFilterQuery hisTreatmentFilterQuery = new HisTreatmentFilterQuery();
            hisTreatmentFilterQuery.TDL_FIRST_EXAM_ROOM_IDs = emergencyRoomIds;
            hisTreatmentFilterQuery.IN_TIME_TO = num.Value;
            hisTreatmentFilterQuery.IS_OUT = false;
            hisTreatmentFilterQuery.IS_PAUSE = false;
            hisTreatmentFilterQuery.IS_LOCK_FEE = false;
            hisTreatmentFilterQuery.TDL_TREATMENT_TYPE_ID = 1L;
            List<HIS_TREATMENT> list = new HisTreatmentGet().Get(hisTreatmentFilterQuery);
            if (list == null || list.Count == 0)
            {
                return;
            }
            CommonParam commonParam = new CommonParam();
            List<HIS_TREATMENT> list2 = new List<HIS_TREATMENT>();
            List<HIS_TREATMENT> list3 = new List<HIS_TREATMENT>();
            foreach (HIS_TREATMENT item in list)
            {
                if (list2.Count >= 200 && list3.Count >= 20)
                {
                    break;
                }
                if (EmergencyInPatientUtil.HasEmergencyPta(item.ID, commonParam))
                {
                    if (list3.Count < 20)
                    {
                        list3.Add(item);
                    }
                }
                else if (list2.Count < 200)
                {
                    list2.Add(item);
                }
            }
            list = list2.Concat(list3).ToList();
            if (list.Count == 0)
            {
                return;
            }
            LogSystem.Info($"Tien trinh chuyen dien Cap cuu: {list2.Count} ho so can chuyen dien, {list3.Count} ho so can dong bo lai cot tong hop");
            foreach (HIS_TREATMENT item2 in list)
            {
                try
                {
                    CommonParam paramEmergency = new CommonParam();
                    long requestRoomId = (item2.TDL_FIRST_EXAM_ROOM_ID.HasValue ? item2.TDL_FIRST_EXAM_ROOM_ID.Value : 0);
                    HisTreatmentEmergencyInPatient hisTreatmentEmergencyInPatient = new HisTreatmentEmergencyInPatient(paramEmergency);
                    if (!hisTreatmentEmergencyInPatient.Apply(item2, requestRoomId))
                    {
                        LogSystem.Warn("Chuyen dien Noi tru cho benh nhan luu Cap cuu that bai. TreatmentId=" + item2.ID);
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error("Loi khi chuyen dien Noi tru. TreatmentId=" + item2.ID, ex);
                }
            }
        }

        /// <summary>
        /// Lop kiem tra TAI CHO cho MOT ho so. Goi o dau luong truoc khi luong do doc hoac chot so tien.
        /// Thoat som theo thu tu re tien dan: chua khai cau hinh -> khong phai benh nhan Cap cuu ->
        /// da co dong dien Noi tru do quy tac Cap cuu sinh.
        /// Khong bao gio nem exception ra ngoai: luong goc khong duoc hong vi buoc ra soat nay.
        /// </summary>
        public static void Ensure(long treatmentId)
        {
            try
            {
                if (EmergencyInPatientUtil.IsEnabled && treatmentId > 0)
                {
                    CommonParam paramEmergency = new CommonParam();
                    HIS_TREATMENT byId = new HisTreatmentGet().GetById(treatmentId);
                    if (byId != null && EmergencyInPatientUtil.IsEmergencyTreatment(byId))
                    {
                        long requestRoomId = (byId.TDL_FIRST_EXAM_ROOM_ID.HasValue ? byId.TDL_FIRST_EXAM_ROOM_ID.Value : 0);
                        new HisTreatmentEmergencyInPatient(paramEmergency).Apply(byId, requestRoomId);
                    }
                }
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
        private const int MAX_RESYNC_PER_TURN = 20;

    }
}
