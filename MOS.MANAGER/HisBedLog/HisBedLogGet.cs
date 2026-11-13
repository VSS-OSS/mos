using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatmentBedRoom;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBedLog
{
    partial class HisBedLogGet : BusinessBase
    {
        internal HisBedLogGet()
            : base()
        {

        }

        internal HisBedLogGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_BED_LOG> Get(HisBedLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBedLogDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BED_LOG GetById(long id)
        {
            try
            {
                return GetById(id, new HisBedLogFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BED_LOG GetById(long id, HisBedLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBedLogDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_BED_LOG> GetByBedId(long id)
        {
            HisBedLogFilterQuery filter = new HisBedLogFilterQuery();
            filter.BED_ID = id;
            return this.Get(filter);
        }

        internal List<HIS_BED_LOG> GetByTreatmentBedRoomId(long id)
        {
            HisBedLogFilterQuery filter = new HisBedLogFilterQuery();
            filter.TREATMENT_BED_ROOM_ID = id;
            return this.Get(filter);
        }

        internal List<HIS_BED_LOG> GetByTreatmentBedRoomIds(List<long> treatmentBedRoomIds)
        {
            if (IsNotNullOrEmpty(treatmentBedRoomIds))
            {
                HisBedLogFilterQuery filter = new HisBedLogFilterQuery();
                filter.TREATMENT_BED_ROOM_IDs = treatmentBedRoomIds;
                return this.Get(filter);
            }
            return null;
        }

        internal List<HIS_BED_LOG> GetByIds(List<long> ids)
        {
            if (IsNotNullOrEmpty(ids))
            {
                HisBedLogFilterQuery filter = new HisBedLogFilterQuery();
                filter.IDs = ids;
                return this.Get(filter);
            }
            return null;
        }

        internal List<V_HIS_BED_LOG> GetViewByIds(List<long> ids)
        {
            if (IsNotNullOrEmpty(ids))
            {
                HisBedLogViewFilterQuery filter = new HisBedLogViewFilterQuery();
                filter.IDs = ids;
                return this.GetView(filter);
            }
            return null;
        }

        /// <summary>
        /// Lay ban ghi nam giuong duoc chi dinh gan nhat trong buong benh ma BN DANG nam.
        /// Tra ve null neu BN chua nam buong nao, hoac chua co lan nam giuong nao trong buong hien tai.
        /// </summary>
        internal HIS_BED_LOG GetLastAssignedInCurrentBedRoom(long treatmentId)
        {
            try
            {
                //Buong benh BN dang nam: ban ghi HIS_TREATMENT_BED_ROOM chua co REMOVE_TIME.
                //Chuyen khoa/chuyen buong se sinh ban ghi moi nen chi lay trong pham vi buong hien tai.
                List<HIS_TREATMENT_BED_ROOM> treatmentBedRooms = new HisTreatmentBedRoomGet(param).GetCurrentInByTreatmentId(treatmentId);
                if (!IsNotNullOrEmpty(treatmentBedRooms))
                {
                    return null;
                }

                //Ve ly thuyet chi co 1 ban ghi dang mo. Neu du lieu co nhieu ban ghi thi lay ban ghi vao buong sau cung
                //de khong tra nham giuong cua buong cu.
                HIS_TREATMENT_BED_ROOM currentBedRoom = treatmentBedRooms[0];
                foreach (HIS_TREATMENT_BED_ROOM treatmentBedRoom in treatmentBedRooms)
                {
                    if (treatmentBedRoom.ADD_TIME > currentBedRoom.ADD_TIME
                        || (treatmentBedRoom.ADD_TIME == currentBedRoom.ADD_TIME && treatmentBedRoom.ID > currentBedRoom.ID))
                    {
                        currentBedRoom = treatmentBedRoom;
                    }
                }

                List<HIS_BED_LOG> bedLogs = this.GetByTreatmentBedRoomId(currentBedRoom.ID);
                if (!IsNotNullOrEmpty(bedLogs))
                {
                    return null;
                }

                //Sap xep trong bo nho, khong dat ORDER_FIELD cho DAO: neu param cua request da co Start/Limit
                //thi DAO se phan trang va co the cat mat ban ghi moi nhat.
                //Nhieu ban ghi cung START_TIME (gio nhap lam tron) thi lay ban ghi co ID lon hon.
                HIS_BED_LOG lastBedLog = bedLogs[0];
                foreach (HIS_BED_LOG bedLog in bedLogs)
                {
                    if (bedLog.START_TIME > lastBedLog.START_TIME
                        || (bedLog.START_TIME == lastBedLog.START_TIME && bedLog.ID > lastBedLog.ID))
                    {
                        lastBedLog = bedLog;
                    }
                }

                return lastBedLog;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_BED_LOG> GetByServiceReqId(long serviceReqId)
        {
            HisBedLogFilterQuery filter = new HisBedLogFilterQuery();
            filter.SERVICE_REQ_ID = serviceReqId;
            return this.Get(filter);
        }

        internal List<HIS_BED_LOG> GetByServiceReqIds(List<long> serviceReqIds)
        {
            if (IsNotNullOrEmpty(serviceReqIds))
            {
                HisBedLogFilterQuery filter = new HisBedLogFilterQuery();
                filter.SERVICE_REQ_IDs = serviceReqIds;
                return this.Get(filter);
            }
            return null;
        }
    }
}
