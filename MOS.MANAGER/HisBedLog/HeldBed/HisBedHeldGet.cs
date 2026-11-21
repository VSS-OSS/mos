using System;
using System.Collections.Generic;
using System.Linq;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBed;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;

namespace MOS.MANAGER.HisBedLog.HeldBed
{
    internal class HisBedHeldGet : BusinessBase
    {
        internal HisBedHeldGet()
        {
        }

        internal HisBedHeldGet(CommonParam paramGet)
            : base(paramGet)
        {
        }

        internal List<HisBedHeldSDO> Get(List<long> bedIds, List<long> treatmentIds)
        {
            List<HisBedHeldSDO> list = new List<HisBedHeldSDO>();
            try
            {
                bool flag = IsNotNullOrEmpty(bedIds);
                bool flag2 = IsNotNullOrEmpty(treatmentIds);
                if (!flag && !flag2)
                {
                    return list;
                }
                List<long> tREATMENT_IDs = (flag2 ? treatmentIds.Distinct().ToList() : null);
                List<HIS_TREATMENT_BED_ROOM> treatmentBedRooms = null;
                if (flag)
                {
                    List<HIS_BED> beds = GetBeds(bedIds);
                    if (beds == null)
                    {
                        return null;
                    }
                    List<long> list2 = beds.Select((HIS_BED o) => o.BED_ROOM_ID).Distinct().ToList();
                    HisTreatmentBedRoomFilterQuery hisTreatmentBedRoomFilterQuery = new HisTreatmentBedRoomFilterQuery();
                    hisTreatmentBedRoomFilterQuery.IS_IN_ROOM = true;
                    hisTreatmentBedRoomFilterQuery.TREATMENT_IDs = tREATMENT_IDs;
                    hisTreatmentBedRoomFilterQuery.BED_ROOM_IDs = list2;
                    treatmentBedRooms = (IsNotNullOrEmpty(list2) ? new HisTreatmentBedRoomGet(base.param).Get(hisTreatmentBedRoomFilterQuery) : new List<HIS_TREATMENT_BED_ROOM>());
                    if (base.param.HasException || treatmentBedRooms == null)
                    {
                        LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT_BED_ROOM theo buong.");
                        return null;
                    }
                    string sql = DAOWorker.SqlDAO.AddInClause(bedIds.Distinct().ToList(), "SELECT bl.* FROM HIS_BED_LOG bl JOIN HIS_TREATMENT_BED_ROOM tbr ON tbr.ID = bl.TREATMENT_BED_ROOM_ID WHERE tbr.REMOVE_TIME IS NULL AND %IN_CLAUSE%", "bl.BED_ID");
                    List<HIS_BED_LOG> sql2 = DAOWorker.SqlDAO.GetSql<HIS_BED_LOG>(sql, new object[0]);
                    if (sql2 == null)
                    {
                        LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_BED_LOG cua cac giuong.");
                        return null;
                    }
                    List<long> list3 = (from id in sql2.Select((HIS_BED_LOG o) => o.TREATMENT_BED_ROOM_ID).Distinct()
                        where !treatmentBedRooms.Exists((HIS_TREATMENT_BED_ROOM t) => t.ID == id)
                        select id).ToList();
                    if (IsNotNullOrEmpty(list3))
                    {
                        HisTreatmentBedRoomFilterQuery hisTreatmentBedRoomFilterQuery2 = new HisTreatmentBedRoomFilterQuery();
                        hisTreatmentBedRoomFilterQuery2.IS_IN_ROOM = true;
                        hisTreatmentBedRoomFilterQuery2.TREATMENT_IDs = tREATMENT_IDs;
                        hisTreatmentBedRoomFilterQuery2.IDs = list3;
                        List<HIS_TREATMENT_BED_ROOM> list4 = new HisTreatmentBedRoomGet(base.param).Get(hisTreatmentBedRoomFilterQuery2);
                        if (base.param.HasException || list4 == null)
                        {
                            LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT_BED_ROOM theo giuong.");
                            return null;
                        }
                        treatmentBedRooms.AddRange(list4);
                    }
                }
                else
                {
                    HisTreatmentBedRoomFilterQuery hisTreatmentBedRoomFilterQuery3 = new HisTreatmentBedRoomFilterQuery();
                    hisTreatmentBedRoomFilterQuery3.IS_IN_ROOM = true;
                    hisTreatmentBedRoomFilterQuery3.TREATMENT_IDs = tREATMENT_IDs;
                    treatmentBedRooms = new HisTreatmentBedRoomGet(base.param).Get(hisTreatmentBedRoomFilterQuery3);
                    if (base.param.HasException)
                    {
                        LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT_BED_ROOM.");
                        return null;
                    }
                }
                if (!IsNotNullOrEmpty(treatmentBedRooms))
                {
                    return list;
                }
                List<long> ids = treatmentBedRooms.Select((HIS_TREATMENT_BED_ROOM o) => o.TREATMENT_ID).Distinct().ToList();
                List<HIS_TREATMENT> byIds = new HisTreatmentGet(base.param).GetByIds(ids);
                if (base.param.HasException || byIds == null)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_TREATMENT.");
                    return null;
                }
                byIds = byIds.Where((HIS_TREATMENT o) => !o.IS_PAUSE.HasValue || o.IS_PAUSE.Value != 1).ToList();
                if (!IsNotNullOrEmpty(byIds))
                {
                    return list;
                }
                List<long> openTreatmentIds = byIds.Select((HIS_TREATMENT o) => o.ID).ToList();
                string sql3 = DAOWorker.SqlDAO.AddInClause(openTreatmentIds, "SELECT * FROM HIS_DEPARTMENT_TRAN WHERE %IN_CLAUSE%", "TREATMENT_ID");
                List<HIS_DEPARTMENT_TRAN> departmentTrans = DAOWorker.SqlDAO.GetSql<HIS_DEPARTMENT_TRAN>(sql3, new object[0]);
                if (departmentTrans == null)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_DEPARTMENT_TRAN.");
                    return null;
                }
                List<HIS_TREATMENT_BED_ROOM> list5 = treatmentBedRooms.Where((HIS_TREATMENT_BED_ROOM o) => openTreatmentIds.Contains(o.TREATMENT_ID) && !IsTransferredOut(o, departmentTrans)).ToList();
                if (!IsNotNullOrEmpty(list5))
                {
                    return list;
                }
                List<HIS_BED_LOG> byTreatmentBedRoomIds = new HisBedLogGet(base.param).GetByTreatmentBedRoomIds(list5.Select((HIS_TREATMENT_BED_ROOM o) => o.ID).ToList());
                if (base.param.HasException)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_BED_LOG.");
                    return null;
                }
                if (!IsNotNullOrEmpty(byTreatmentBedRoomIds))
                {
                    return list;
                }
                foreach (HIS_TREATMENT_BED_ROOM treatmentBedRoom in list5)
                {
                    HIS_BED_LOG hIS_BED_LOG = null;
                    foreach (HIS_BED_LOG item in byTreatmentBedRoomIds)
                    {
                        if (item.TREATMENT_BED_ROOM_ID == treatmentBedRoom.ID && (hIS_BED_LOG == null || item.START_TIME > hIS_BED_LOG.START_TIME || (item.START_TIME == hIS_BED_LOG.START_TIME && item.ID > hIS_BED_LOG.ID)))
                        {
                            hIS_BED_LOG = item;
                        }
                    }
                    if (hIS_BED_LOG != null && (!flag || bedIds.Contains(hIS_BED_LOG.BED_ID)))
                    {
                        HIS_TREATMENT hIS_TREATMENT = byIds.FirstOrDefault((HIS_TREATMENT o) => o.ID == treatmentBedRoom.TREATMENT_ID);
                        HisBedHeldSDO hisBedHeldSDO = new HisBedHeldSDO();
                        hisBedHeldSDO.BedId = hIS_BED_LOG.BED_ID;
                        hisBedHeldSDO.BedLogId = hIS_BED_LOG.ID;
                        hisBedHeldSDO.TreatmentBedRoomId = treatmentBedRoom.ID;
                        hisBedHeldSDO.TreatmentId = treatmentBedRoom.TREATMENT_ID;
                        hisBedHeldSDO.TreatmentCode = hIS_TREATMENT?.TREATMENT_CODE;
                        hisBedHeldSDO.PatientName = hIS_TREATMENT?.TDL_PATIENT_NAME;
                        hisBedHeldSDO.StartTime = hIS_BED_LOG.START_TIME;
                        hisBedHeldSDO.FinishTime = hIS_BED_LOG.FINISH_TIME;
                        list.Add(hisBedHeldSDO);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                list = null;
            }
            return list;
        }

        private bool IsTransferredOut(HIS_TREATMENT_BED_ROOM treatmentBedRoom, List<HIS_DEPARTMENT_TRAN> departmentTrans)
        {
            if (treatmentBedRoom.CO_TREATMENT_ID.HasValue || !IsNotNullOrEmpty(departmentTrans))
            {
                return false;
            }
            V_HIS_BED_ROOM bedRoom = ((HisBedRoomCFG.DATA != null) ? HisBedRoomCFG.DATA.FirstOrDefault((V_HIS_BED_ROOM o) => o.ID == treatmentBedRoom.BED_ROOM_ID) : null);
            if (bedRoom == null)
            {
                return false;
            }
            List<HIS_DEPARTMENT_TRAN> source = departmentTrans.Where((HIS_DEPARTMENT_TRAN o) => o.TREATMENT_ID == treatmentBedRoom.TREATMENT_ID).ToList();
            HIS_DEPARTMENT_TRAN lastInDepartment = (from o in source
                where o.DEPARTMENT_ID == bedRoom.DEPARTMENT_ID
                orderby o.ID descending
                select o).FirstOrDefault();
            if (lastInDepartment == null)
            {
                return false;
            }
            return source.Any((HIS_DEPARTMENT_TRAN o) => o.ID > lastInDepartment.ID && o.DEPARTMENT_ID != bedRoom.DEPARTMENT_ID);
        }

        private List<HIS_BED> GetBeds(List<long> bedIds)
        {
            List<long> ids = bedIds.Distinct().ToList();
            List<HIS_BED> beds = ((HisBedCFG.DATA != null) ? HisBedCFG.DATA.Where((HIS_BED o) => ids.Contains(o.ID)).ToList() : new List<HIS_BED>());
            List<long> list = ids.Where((long o) => !beds.Exists((HIS_BED b) => b.ID == o)).ToList();
            if (IsNotNullOrEmpty(list))
            {
                HisBedFilterQuery hisBedFilterQuery = new HisBedFilterQuery();
                hisBedFilterQuery.IDs = list;
                List<HIS_BED> list2 = new HisBedGet(base.param).Get(hisBedFilterQuery);
                if (base.param.HasException)
                {
                    LogSystem.Warn("HisBedHeldGet => khong doc duoc HIS_BED.");
                    return null;
                }
                if (IsNotNullOrEmpty(list2))
                {
                    beds.AddRange(list2);
                }
            }
            return beds;
        }
    }
}
