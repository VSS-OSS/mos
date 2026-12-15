using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBed;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBedLog.HeldBed
{
    /// <summary>
    /// Viec 63227: xac dinh benh nhan dang giu giuong.
    /// Benh nhan dang giu giuong X khi dong thoi:
    ///  - Co lan vao buong con hieu luc (HIS_TREATMENT_BED_ROOM chua co REMOVE_TIME)
    ///  - Ho so chua ket thuc dieu tri (HIS_TREATMENT.IS_PAUSE khac 1; ket thuc tam van ghi OUT_TIME nhung chua ra khoi buong)
    ///  - Chua chuyen sang khoa khac sau lan vao khoa cua buong do (ap dung cho buong cua khoa chinh,
    ///    khong ap dung cho buong dieu tri ket hop vi buong dieu tri ket hop duoc dong khi ket thuc dieu tri ket hop)
    ///  - Ban ghi nam giuong gan nhat cua lan vao buong do la giuong X (START_TIME lon nhat, trung thi ID lon nhat),
    ///    ke ca khi ban ghi da co gio ket thuc.
    /// </summary>
    class HisBedHeldGet : BusinessBase
    {
        internal HisBedHeldGet()
            : base()
        {
        }

        internal HisBedHeldGet(CommonParam paramGet)
            : base(paramGet)
        {
        }

        /// <summary>
        /// Lay benh nhan dang giu giuong. Truyen ca hai danh sach thi lay giao cua hai dieu kien.
        /// Tra ve null khi khong doc duoc du lieu (nguoi goi phai chan, khong duoc coi nhu khong co ai giu giuong).
        /// </summary>
        /// <param name="bedIds">Danh sach giuong can lay nguoi dang giu</param>
        /// <param name="treatmentIds">Danh sach ho so can lay giuong dang giu</param>
        /// <returns></returns>
        internal List<HisBedHeldSDO> Get(List<long> bedIds, List<long> treatmentIds)
        {
            List<HisBedHeldSDO> result = new List<HisBedHeldSDO>();
            try
            {
                bool hasBed = IsNotNullOrEmpty(bedIds);
                bool hasTreatment = IsNotNullOrEmpty(treatmentIds);
                if (!hasBed && !hasTreatment)
                {
                    return result;
                }

                //1. Lan vao buong con hieu luc
                List<long> treatmentIdList = hasTreatment ? treatmentIds.Distinct().ToList() : null;
                List<HIS_TREATMENT_BED_ROOM> treatmentBedRooms = null;
                if (hasBed)
                {
                    List<HIS_BED> beds = this.GetBeds(bedIds);
                    if (beds == null)
                    {
                        return null;
                    }
                    List<long> bedRoomIds = beds.Select(o => o.BED_ROOM_ID).Distinct().ToList();
                    HisTreatmentBedRoomFilterQuery byRoomFilter = new HisTreatmentBedRoomFilterQuery();
                    byRoomFilter.IS_IN_ROOM = true;
                    byRoomFilter.TREATMENT_IDs = treatmentIdList;
                    byRoomFilter.BED_ROOM_IDs = bedRoomIds;
                    treatmentBedRooms = IsNotNullOrEmpty(bedRoomIds) ? new HisTreatmentBedRoomGet(param).Get(byRoomFilter) : new List<HIS_TREATMENT_BED_ROOM>();
                    if (param.HasException || treatmentBedRooms == null)
                    {
                        LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT_BED_ROOM theo buong.");
                        return null;
                    }

                    //Nguoi giu giuong nam o buong khac buong cua giuong (vd chon giuong toan vien o Lich su giuong): lay them cac lan
                    //vao buong dang mo co ban ghi nam giuong tren cac giuong can lay
                    Dictionary<string, object> psCross = new Dictionary<string, object>();
                    string sqlCross = "SELECT bl.* FROM HIS_BED_LOG bl JOIN HIS_TREATMENT_BED_ROOM tbr ON tbr.ID = bl.TREATMENT_BED_ROOM_ID WHERE tbr.REMOVE_TIME IS NULL AND "
                        + SqlBind.AddIn(psCross, "bl.BED_ID", bedIds.Distinct().ToList());
                    List<HIS_BED_LOG> crossBedLogs = DAOWorker.SqlDAO.GetSql<HIS_BED_LOG>(sqlCross, psCross);
                    if (crossBedLogs == null)
                    {
                        LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_BED_LOG cua cac giuong.");
                        return null;
                    }
                    List<long> extraIds = crossBedLogs.Select(o => o.TREATMENT_BED_ROOM_ID).Distinct()
                        .Where(id => !treatmentBedRooms.Exists(t => t.ID == id)).ToList();
                    if (IsNotNullOrEmpty(extraIds))
                    {
                        HisTreatmentBedRoomFilterQuery extraFilter = new HisTreatmentBedRoomFilterQuery();
                        extraFilter.IS_IN_ROOM = true;
                        extraFilter.TREATMENT_IDs = treatmentIdList;
                        extraFilter.IDs = extraIds;
                        List<HIS_TREATMENT_BED_ROOM> extras = new HisTreatmentBedRoomGet(param).Get(extraFilter);
                        if (param.HasException || extras == null)
                        {
                            LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT_BED_ROOM theo giuong.");
                            return null;
                        }
                        treatmentBedRooms.AddRange(extras);
                    }
                }
                else
                {
                    HisTreatmentBedRoomFilterQuery byTreatmentFilter = new HisTreatmentBedRoomFilterQuery();
                    byTreatmentFilter.IS_IN_ROOM = true;
                    byTreatmentFilter.TREATMENT_IDs = treatmentIdList;
                    treatmentBedRooms = new HisTreatmentBedRoomGet(param).Get(byTreatmentFilter);
                    if (param.HasException)
                    {
                        LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT_BED_ROOM.");
                        return null;
                    }
                }
                if (!IsNotNullOrEmpty(treatmentBedRooms))
                {
                    return result;
                }

                //2. Ho so chua ket thuc dieu tri (IS_PAUSE). Khong dung OUT_TIME: ket thuc tam (IsTemporary) van ghi OUT_TIME
                //nhung khong dong buong, nguoi benh van nam buong nen van giu giuong.
                List<long> allTreatmentIds = treatmentBedRooms.Select(o => o.TREATMENT_ID).Distinct().ToList();
                List<HIS_TREATMENT> treatments = new HisTreatmentGet(param).GetByIds(allTreatmentIds);
                if (param.HasException || treatments == null)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT.");
                    return null;
                }
                treatments = treatments.Where(o => !(o.IS_PAUSE.HasValue && o.IS_PAUSE.Value == Constant.IS_TRUE)).ToList();
                if (!IsNotNullOrEmpty(treatments))
                {
                    return result;
                }
                List<long> openTreatmentIds = treatments.Select(o => o.ID).ToList();

                //3. Chua chuyen khoa: lay mot lan danh sach chuyen khoa cua cac ho so. SqlDAO tra null khi loi truy van.
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string sql = "SELECT * FROM HIS_DEPARTMENT_TRAN WHERE " + SqlBind.AddIn(ps, "TREATMENT_ID", openTreatmentIds);
                List<HIS_DEPARTMENT_TRAN> departmentTrans = DAOWorker.SqlDAO.GetSql<HIS_DEPARTMENT_TRAN>(sql, ps);
                if (departmentTrans == null)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_DEPARTMENT_TRAN.");
                    return null;
                }

                List<HIS_TREATMENT_BED_ROOM> holdingBedRooms = treatmentBedRooms
                    .Where(o => openTreatmentIds.Contains(o.TREATMENT_ID) && !this.IsTransferredOut(o, departmentTrans))
                    .ToList();
                if (!IsNotNullOrEmpty(holdingBedRooms))
                {
                    return result;
                }

                //4. Ban ghi nam giuong gan nhat cua tung lan vao buong
                List<HIS_BED_LOG> bedLogs = new HisBedLogGet(param).GetByTreatmentBedRoomIds(holdingBedRooms.Select(o => o.ID).ToList());
                if (param.HasException)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_BED_LOG.");
                    return null;
                }
                if (!IsNotNullOrEmpty(bedLogs))
                {
                    return result;
                }

                foreach (HIS_TREATMENT_BED_ROOM treatmentBedRoom in holdingBedRooms)
                {
                    //Sap xep trong bo nho, cung cach lay giuong gan nhat cua khoa 01412 (GetLastAssignedInCurrentBedRoom)
                    HIS_BED_LOG lastBedLog = null;
                    foreach (HIS_BED_LOG bedLog in bedLogs)
                    {
                        if (bedLog.TREATMENT_BED_ROOM_ID != treatmentBedRoom.ID)
                        {
                            continue;
                        }
                        if (lastBedLog == null
                            || bedLog.START_TIME > lastBedLog.START_TIME
                            || (bedLog.START_TIME == lastBedLog.START_TIME && bedLog.ID > lastBedLog.ID))
                        {
                            lastBedLog = bedLog;
                        }
                    }

                    if (lastBedLog == null)
                    {
                        continue;
                    }
                    if (hasBed && !bedIds.Contains(lastBedLog.BED_ID))
                    {
                        continue;
                    }

                    HIS_TREATMENT treatment = treatments.FirstOrDefault(o => o.ID == treatmentBedRoom.TREATMENT_ID);
                    HisBedHeldSDO held = new HisBedHeldSDO();
                    held.BedId = lastBedLog.BED_ID;
                    held.BedLogId = lastBedLog.ID;
                    held.TreatmentBedRoomId = treatmentBedRoom.ID;
                    held.TreatmentId = treatmentBedRoom.TREATMENT_ID;
                    held.TreatmentCode = treatment != null ? treatment.TREATMENT_CODE : null;
                    held.PatientName = treatment != null ? treatment.TDL_PATIENT_NAME : null;
                    held.StartTime = lastBedLog.START_TIME;
                    held.FinishTime = lastBedLog.FINISH_TIME;
                    result.Add(held);
                }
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
        /// Benh nhan da chuyen sang khoa khac sau lan vao khoa cua buong (yeu cau chuyen khoa da tao, ke ca chua tiep nhan).
        /// Chuyen khoa khong chon "tu dong roi buong" thi lan vao buong cu van mo, phai dua vao danh sach chuyen khoa.
        /// </summary>
        private bool IsTransferredOut(HIS_TREATMENT_BED_ROOM treatmentBedRoom, List<HIS_DEPARTMENT_TRAN> departmentTrans)
        {
            //Buong dieu tri ket hop chi nha khi roi buong hoac ket thuc dieu tri ket hop
            if (treatmentBedRoom.CO_TREATMENT_ID.HasValue || !IsNotNullOrEmpty(departmentTrans))
            {
                return false;
            }

            V_HIS_BED_ROOM bedRoom = HisBedRoomCFG.DATA != null ? HisBedRoomCFG.DATA.FirstOrDefault(o => o.ID == treatmentBedRoom.BED_ROOM_ID) : null;
            if (bedRoom == null)
            {
                return false;
            }

            List<HIS_DEPARTMENT_TRAN> ofTreatment = departmentTrans.Where(o => o.TREATMENT_ID == treatmentBedRoom.TREATMENT_ID).ToList();
            HIS_DEPARTMENT_TRAN lastInDepartment = ofTreatment
                .Where(o => o.DEPARTMENT_ID == bedRoom.DEPARTMENT_ID)
                .OrderByDescending(o => o.ID)
                .FirstOrDefault();
            if (lastInDepartment == null)
            {
                return false;
            }
            return ofTreatment.Any(o => o.ID > lastInDepartment.ID && o.DEPARTMENT_ID != bedRoom.DEPARTMENT_ID);
        }

        /// <summary>
        /// Lay thong tin giuong, uu tien danh sach giuong dang hoat dong trong RAM, thieu thi doc DB
        /// (giuong da ngung hoat dong van co the con nguoi giu)
        /// </summary>
        private List<HIS_BED> GetBeds(List<long> bedIds)
        {
            List<long> ids = bedIds.Distinct().ToList();
            List<HIS_BED> beds = HisBedCFG.DATA != null ? HisBedCFG.DATA.Where(o => ids.Contains(o.ID)).ToList() : new List<HIS_BED>();
            List<long> missingIds = ids.Where(o => !beds.Exists(b => b.ID == o)).ToList();
            if (IsNotNullOrEmpty(missingIds))
            {
                HisBedFilterQuery bedFilter = new HisBedFilterQuery();
                bedFilter.IDs = missingIds;
                List<HIS_BED> others = new HisBedGet(param).Get(bedFilter);
                if (param.HasException)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_BED.");
                    return null;
                }
                if (IsNotNullOrEmpty(others))
                {
                    beds.AddRange(others);
                }
            }
            return beds;
        }
    }
}
