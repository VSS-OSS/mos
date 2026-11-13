using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisServiceReq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatmentBedRoom
{
    partial class HisTreatmentBedRoomGet : BusinessBase
    {
        internal HisTreatmentBedRoomGet()
            : base()
        {

        }

        internal HisTreatmentBedRoomGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TREATMENT_BED_ROOM> Get(HisTreatmentBedRoomFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentBedRoomDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_TREATMENT_BED_ROOM> GetView(HisTreatmentBedRoomViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentBedRoomDAO.GetView(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<L_HIS_TREATMENT_BED_ROOM> GetLView(HisTreatmentBedRoomLViewFilterQuery filter)
        {
            try
            {
                //Cac che do loc khac giu nguyen duong cu: DAO phan trang truc tiep tren query
                if (!filter.NO_PRESCRIPTION_FROM.HasValue && !filter.NO_PRESCRIPTION_TO.HasValue)
                {
                    return DAOWorker.HisTreatmentBedRoomDAO.GetLView(filter.Query(), param);
                }

                //Che do loc "BN chua ke don trong khoang": phai loai ho so da co don TRUOC khi phan trang.
                //Neu de DAO phan trang truoc thi moi trang bi khuyet ban ghi va tong so ban ghi tra ve
                //la so chua loc => bo sot benh nhan chua ke don.
                CommonParam paramNoPaging = new CommonParam();
                List<L_HIS_TREATMENT_BED_ROOM> bedRooms = DAOWorker.HisTreatmentBedRoomDAO.GetLView(filter.Query(), paramNoPaging);
                if (paramNoPaging.HasException)
                {
                    param.HasException = true;
                }

                if (IsNotNullOrEmpty(bedRooms))
                {
                    HisServiceReqFilterQuery srFilter = new HisServiceReqFilterQuery();
                    srFilter.SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT};
                    if (filter.NO_PRESCRIPTION_FROM.HasValue)
                    {
                        srFilter.INTRUCTION_DATE_FROM = filter.NO_PRESCRIPTION_FROM;
                    }
                    if (filter.NO_PRESCRIPTION_TO.HasValue)
                    {
                        srFilter.INTRUCTION_DATE_TO = filter.NO_PRESCRIPTION_TO;
                    }

                    List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(srFilter);
                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        List<HIS_SERVICE_REQ> lstServiceReq = serviceReqs.Where(o => o.PARENT_ID == null).ToList();
                        if (IsNotNullOrEmpty(lstServiceReq))
                        {
                            List<long> treatmentIds = lstServiceReq.Select(o => o.TREATMENT_ID).Distinct().ToList();
                            if (IsNotNullOrEmpty(treatmentIds))
                            {
                                bedRooms = bedRooms.Where(o => !treatmentIds.Contains(o.TREATMENT_ID)).ToList();
                            }
                        }
                    }
                }

                //Phan trang lai tren tap da loc, tong so ban ghi la so thuc te sau khi loai ho so da ke don.
                //Dieu kien phan trang giu dung nhu tang DAO (chi phan trang khi co ORDER_FIELD/ORDER_DIRECTION)
                if (!String.IsNullOrWhiteSpace(filter.ORDER_FIELD)
                    && !String.IsNullOrWhiteSpace(filter.ORDER_DIRECTION)
                    && param.Start.HasValue && param.Limit.HasValue)
                {
                    int totalCount = (bedRooms != null ? bedRooms.Count : 0);
                    param.Count = totalCount;
                    if (totalCount > 0 && !(totalCount <= param.Limit.Value && param.Start.Value == 0))
                    {
                        bedRooms = bedRooms.Skip(param.Start.Value).Take(param.Limit.Value).ToList();
                    }
                }

                return bedRooms;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_TREATMENT_BED_ROOM_1> GetView1(HisTreatmentBedRoomView1FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentBedRoomDAO.GetView1(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_TREATMENT_BED_ROOM> GetViewCurrentIn(long? bedRoomId, long? treatmentId)
        {
            try
            {
                HisTreatmentBedRoomViewFilterQuery filter = new HisTreatmentBedRoomViewFilterQuery();
                filter.BED_ROOM_ID = bedRoomId;
                filter.TREATMENT_ID = treatmentId;
                filter.IS_IN_ROOM = true;
                return this.GetView(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_TREATMENT_BED_ROOM> GetViewCurrentInByTreatmentId(long treatmentId)
        {
            return this.GetViewCurrentIn(null, treatmentId);
        }

        internal List<V_HIS_TREATMENT_BED_ROOM> GetViewCurrentInByBedRoomId(long bedRoomId)
        {
            return this.GetViewCurrentIn(bedRoomId, null);
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetCurrentInByBedRoomId(long bedRoomId)
        {
            return this.GetCurrentIn(bedRoomId, null);
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetCurrentInByTreatmentId(long treatmentId)
        {
            return this.GetCurrentIn(null, treatmentId);
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetCurrentInByCoTreatmentId(long coTreatmentId)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.CO_TREATMENT_ID = coTreatmentId;
                filter.IS_IN_ROOM = true;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetCurrentIn(long? bedRoomId, long? treatmentId)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.BED_ROOM_ID = bedRoomId;
                filter.TREATMENT_ID = treatmentId;
                filter.IS_IN_ROOM = true;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_BED_ROOM GetById(long id)
        {
            try
            {
                return GetById(id, new HisTreatmentBedRoomFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_BED_ROOM GetById(long id, HisTreatmentBedRoomFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentBedRoomDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetByTreatmentId(long id)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.TREATMENT_ID = id;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetByBedRoomId(long id)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.BED_ROOM_ID = id;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetByBedId(long id)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.BED_ID = id;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TREATMENT_BED_ROOM GetViewById(long id)
        {
            HisTreatmentBedRoomViewFilterQuery filter = new HisTreatmentBedRoomViewFilterQuery();
            filter.ID = id;
            List<V_HIS_TREATMENT_BED_ROOM> data = this.GetView(filter);
            return data != null ? data[0] : null;
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetByIds(List<long> ids)
        {
            if (IsNotNullOrEmpty(ids))
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.IDs = ids;
                return this.Get(filter);
            }
            return null;
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetByCoTreatmentId(long coTreatmentId)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.CO_TREATMENT_ID = coTreatmentId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_TREATMENT_BED_ROOM> GetByTreatmentRoomId(long id)
        {
            try
            {
                HisTreatmentBedRoomFilterQuery filter = new HisTreatmentBedRoomFilterQuery();
                filter.TREATMENT_ROOM_ID = id;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_TREATMENT_BED_ROOM> GetByViewTreatmentId(long id)
        {
            try
            {
                HisTreatmentBedRoomViewFilterQuery filter = new HisTreatmentBedRoomViewFilterQuery();
                filter.TREATMENT_ID = id;
                return this.GetView(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
