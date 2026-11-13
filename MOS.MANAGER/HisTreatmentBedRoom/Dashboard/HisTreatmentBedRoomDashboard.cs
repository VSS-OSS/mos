using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBed;
using MOS.MANAGER.HisBedRoom;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatmentBedRoom.Dashboard
{
    class HisTreatmentBedRoomDashboard : BusinessBase
    {
        private const string BED_STATUS__OCCUPIED = "OCCUPIED";
        private const string BED_STATUS__EMPTY = "EMPTY";

        internal HisTreatmentBedRoomDashboard()
            : base()
        {

        }

        internal HisTreatmentBedRoomDashboard(CommonParam param)
            : base(param)
        {

        }

        internal HisTreatmentBedRoomDashboardSDO Run(HisTreatmentBedRoomDashboardFilterSDO data)
        {
            HisTreatmentBedRoomDashboardSDO result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNullOrEmpty(data.BED_ROOM_IDs);
                if (!valid)
                {
                    return null;
                }

                List<long> bedRoomIds = data.BED_ROOM_IDs.Distinct().ToList();

                //A: danh sach ho so dang dieu tri tai cac buong/phong da chon
                List<V_HIS_TREATMENT_BED_ROOM_2> inRooms = this.GetTreatmentInRooms(bedRoomIds);
                List<HIS_BED> beds = this.GetBeds(bedRoomIds);
                List<HIS_BED_ROOM> bedRooms = this.GetBedRooms(bedRoomIds);

                result = new HisTreatmentBedRoomDashboardSDO();

                //Noi tru hien tai
                result.CurrentInpatientTotal = inRooms.Select(o => o.TREATMENT_ID).Distinct().Count();

                //Giuong benh - Su dung - Trong (giuong nam ghep chi tinh 1)
                List<long> usedBedIds = inRooms.Where(o => o.BED_ID.HasValue).Select(o => o.BED_ID.Value).Distinct().ToList();
                result.BedTotal = beds.Count;
                result.UsedBedTotal = usedBedIds.Count;
                result.EmptyBedTotal = beds.Count(o => !usedBedIds.Contains(o.ID));

                if (data.DEPARTMENT_ID.HasValue)
                {
                    long todayFrom = Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                    long todayTo = Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "235959");

                    //Cho nhap vien: chuyen khoa den khoa dang thuc hien nhung chua tiep nhan
                    result.WaitingHospitalizeTotal = this.CountWaitingHospitalize(data.DEPARTMENT_ID.Value);

                    //Nhap vien: vao vien trong ngay va khoa nhap vien dau tien la khoa dang thuc hien
                    result.HospitalizeTotal = inRooms
                        .Where(o => o.IN_TIME >= todayFrom && o.IN_TIME <= todayTo
                            && o.HOSPITALIZE_DEPARTMENT_ID.HasValue && o.HOSPITALIZE_DEPARTMENT_ID.Value == data.DEPARTMENT_ID.Value)
                        .Select(o => o.TREATMENT_ID).Distinct().Count();

                    //Xuat vien: ket thuc dieu tri trong ngay tai khoa dang thuc hien
                    result.DischargeTotal = this.CountDischarge(data.DEPARTMENT_ID.Value, todayFrom, todayTo);
                }

                //Che do cham soc
                result.CareLevels = this.MakeCareLevels(inRooms);

                //Chi tiet theo buong/phong benh, bao gom ca giuong trong
                result.Rooms = this.MakeRooms(bedRooms, beds, inRooms);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        /// <summary>
        /// A: V_HIS_TREATMENT_BED_ROOM_2 thuoc cac buong da chon, chua ra khoi buong, ho so khong tam dung
        /// </summary>
        private List<V_HIS_TREATMENT_BED_ROOM_2> GetTreatmentInRooms(List<long> bedRoomIds)
        {
            HisTreatmentBedRoomView2FilterQuery filter = new HisTreatmentBedRoomView2FilterQuery();
            filter.BED_ROOM_IDs = bedRoomIds;
            filter.IS_IN_ROOM = true;
            filter.IS_PAUSE = false;
            List<V_HIS_TREATMENT_BED_ROOM_2> inRooms = new HisTreatmentBedRoomGet(param).GetView2(filter);
            return inRooms ?? new List<V_HIS_TREATMENT_BED_ROOM_2>();
        }

        private List<HIS_BED> GetBeds(List<long> bedRoomIds)
        {
            HisBedFilterQuery filter = new HisBedFilterQuery();
            filter.BED_ROOM_IDs = bedRoomIds;
            List<HIS_BED> beds = new HisBedGet(param).Get(filter);
            return beds ?? new List<HIS_BED>();
        }

        private List<HIS_BED_ROOM> GetBedRooms(List<long> bedRoomIds)
        {
            HisBedRoomFilterQuery filter = new HisBedRoomFilterQuery();
            filter.IDs = bedRoomIds;
            List<HIS_BED_ROOM> bedRooms = new HisBedRoomGet(param).Get(filter);
            return bedRooms ?? new List<HIS_BED_ROOM>();
        }

        private long CountWaitingHospitalize(long departmentId)
        {
            HisDepartmentTranViewFilterQuery filter = new HisDepartmentTranViewFilterQuery();
            filter.DEPARTMENT_ID = departmentId;
            filter.IS_RECEIVE = false;
            List<V_HIS_DEPARTMENT_TRAN> departmentTrans = new HisDepartmentTranGet(param).GetView(filter);
            return IsNotNullOrEmpty(departmentTrans) ? departmentTrans.Select(o => o.TREATMENT_ID).Distinct().Count() : 0;
        }

        private long CountDischarge(long departmentId, long todayFrom, long todayTo)
        {
            HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
            filter.OUT_TIME_FROM = todayFrom;
            filter.OUT_TIME_TO = todayTo;
            filter.END_DEPARTMENT_IDs = new List<long>() { departmentId };
            filter.IS_PAUSE = true;
            List<HIS_TREATMENT> treatments = new HisTreatmentGet(param).Get(filter);
            return IsNotNullOrEmpty(treatments) ? treatments.Count : 0;
        }

        private List<TreatmentBedRoomCareLevelSDO> MakeCareLevels(List<V_HIS_TREATMENT_BED_ROOM_2> inRooms)
        {
            return inRooms.Where(o => o.CARE_LEVEL_ID.HasValue)
                .GroupBy(o => o.CARE_LEVEL_ID.Value)
                .Select(g => new TreatmentBedRoomCareLevelSDO()
                {
                    CareLevelId = g.Key,
                    CareLevelCode = g.Select(o => o.CARE_LEVEL_CODE).FirstOrDefault(),
                    CareLevelName = g.Select(o => o.CARE_LEVEL_NAME).FirstOrDefault(),
                    DisplayColor = g.Select(o => o.DISPLAY_COLOR).FirstOrDefault(),
                    Total = g.Select(o => o.TREATMENT_ID).Distinct().Count()
                })
                .OrderBy(o => o.CareLevelName)
                .ToList();
        }

        private List<TreatmentBedRoomDashboardRoomSDO> MakeRooms(List<HIS_BED_ROOM> bedRooms, List<HIS_BED> beds, List<V_HIS_TREATMENT_BED_ROOM_2> inRooms)
        {
            List<TreatmentBedRoomDashboardRoomSDO> rooms = new List<TreatmentBedRoomDashboardRoomSDO>();
            foreach (HIS_BED_ROOM bedRoom in bedRooms.OrderBy(o => o.BED_ROOM_NAME).ThenBy(o => o.BED_ROOM_CODE))
            {
                TreatmentBedRoomDashboardRoomSDO room = new TreatmentBedRoomDashboardRoomSDO();
                room.BedRoomId = bedRoom.ID;
                room.BedRoomCode = bedRoom.BED_ROOM_CODE;
                room.BedRoomName = bedRoom.BED_ROOM_NAME;

                foreach (HIS_BED bed in beds.Where(o => o.BED_ROOM_ID == bedRoom.ID).OrderBy(o => o.BED_CODE).ThenBy(o => o.BED_NAME))
                {
                    List<V_HIS_TREATMENT_BED_ROOM_2> patients = inRooms
                        .Where(o => o.BED_ID.HasValue && o.BED_ID.Value == bed.ID)
                        .OrderBy(o => o.TDL_PATIENT_NAME)
                        .ToList();

                    if (patients.Count == 0)
                    {
                        room.Beds.Add(new TreatmentBedRoomDashboardBedSDO()
                        {
                            BedId = bed.ID,
                            BedCode = bed.BED_CODE,
                            BedName = bed.BED_NAME,
                            Status = BED_STATUS__EMPTY
                        });
                        continue;
                    }

                    //Giuong nam ghep: moi benh nhan mot dong, cung ma giuong
                    foreach (V_HIS_TREATMENT_BED_ROOM_2 patient in patients)
                    {
                        room.Beds.Add(new TreatmentBedRoomDashboardBedSDO()
                        {
                            BedId = bed.ID,
                            BedCode = bed.BED_CODE,
                            BedName = bed.BED_NAME,
                            Status = BED_STATUS__OCCUPIED,
                            Treatment = this.MakeTreatment(patient)
                        });
                    }
                }

                //Benh nhan da vao buong nhung chua duoc gan giuong
                foreach (V_HIS_TREATMENT_BED_ROOM_2 patient in inRooms
                    .Where(o => o.BED_ROOM_ID == bedRoom.ID && !o.BED_ID.HasValue)
                    .OrderBy(o => o.TDL_PATIENT_NAME))
                {
                    room.Beds.Add(new TreatmentBedRoomDashboardBedSDO()
                    {
                        Status = BED_STATUS__OCCUPIED,
                        Treatment = this.MakeTreatment(patient)
                    });
                }

                rooms.Add(room);
            }
            return rooms;
        }

        private TreatmentBedRoomDashboardTreatmentSDO MakeTreatment(V_HIS_TREATMENT_BED_ROOM_2 data)
        {
            TreatmentBedRoomDashboardTreatmentSDO result = new TreatmentBedRoomDashboardTreatmentSDO();
            result.TreatmentBedRoomId = data.ID;
            result.TreatmentId = data.TREATMENT_ID;
            result.TreatmentCode = data.TREATMENT_CODE;
            result.PatientCode = data.TDL_PATIENT_CODE;
            result.Name = data.TDL_PATIENT_NAME;
            result.Age = this.GetAge(data.TDL_PATIENT_DOB);
            result.Gender = data.TDL_PATIENT_GENDER_NAME;
            result.Diagnosis = this.MakeDiagnosis(data.ICD_CODE, data.ICD_NAME);
            result.DoctorUsername = data.DOCTOR_USERNAME;
            result.CareLevel = data.CARE_LEVEL_ID;
            result.CareLevelName = data.CARE_LEVEL_NAME;
            result.DisplayColor = data.DISPLAY_COLOR;
            result.Pulse = data.DHST_PULSE;
            result.Temperature = data.DHST_TEMPERATURE;
            result.BloodPressure = this.MakeBloodPressure(data.DHST_BLOOD_PRESSURE_MAX, data.DHST_BLOOD_PRESSURE_MIN);
            return result;
        }

        private string MakeDiagnosis(string icdCode, string icdName)
        {
            return String.Join(" ", new List<string>() { icdCode, icdName }.Where(o => !String.IsNullOrWhiteSpace(o)));
        }

        private string MakeBloodPressure(long? max, long? min)
        {
            if (!max.HasValue && !min.HasValue)
            {
                return null;
            }
            return String.Format("{0}/{1}", max.HasValue ? max.Value.ToString() : "", min.HasValue ? min.Value.ToString() : "");
        }

        /// <summary>
        /// Tuoi = nam hien tai - nam sinh (TDL_PATIENT_DOB dang yyyyMMddHHmmss)
        /// </summary>
        private long? GetAge(long dob)
        {
            if (dob <= 0)
            {
                return null;
            }
            long year = dob / 10000000000L;
            if (year <= 0)
            {
                return null;
            }
            return DateTime.Now.Year - year;
        }
    }
}
