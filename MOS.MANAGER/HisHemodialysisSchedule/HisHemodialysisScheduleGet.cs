using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleGet : BusinessBase
    {
        internal HisHemodialysisScheduleGet()
            : base()
        {

        }

        internal HisHemodialysisScheduleGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_HEMODIALYSIS_SCHEDULE> Get(HisHemodialysisScheduleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHemodialysisScheduleDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HEMODIALYSIS_SCHEDULE GetById(long id)
        {
            try
            {
                return GetById(id, new HisHemodialysisScheduleFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HEMODIALYSIS_SCHEDULE GetById(long id, HisHemodialysisScheduleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHemodialysisScheduleDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay cac slot dang song (IS_DELETE != 1) theo danh sach ngay chay - phuc vu check trung R6.
        /// </summary>
        internal List<HIS_HEMODIALYSIS_SCHEDULE> GetActiveByScheduleDates(List<long> scheduleDates)
        {
            try
            {
                if (!IsNotNullOrEmpty(scheduleDates)) return new List<HIS_HEMODIALYSIS_SCHEDULE>();
                HisHemodialysisScheduleSO search = new HisHemodialysisScheduleSO();
                search.listHisHemodialysisScheduleExpression.Add(o => (!o.IS_DELETE.HasValue || o.IS_DELETE.Value != 1)
                    && o.SCHEDULE_DATE.HasValue && scheduleDates.Contains(o.SCHEDULE_DATE.Value));
                return DAOWorker.HisHemodialysisScheduleDAO.Get(search, param) ?? new List<HIS_HEMODIALYSIS_SCHEDULE>();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay cac slot dang song (IS_DELETE != 1) theo Phong + Ngay chay - phuc vu Sao chep lich.
        /// </summary>
        internal List<HIS_HEMODIALYSIS_SCHEDULE> GetActiveByRoomAndDate(long roomId, long scheduleDate)
        {
            try
            {
                HisHemodialysisScheduleSO search = new HisHemodialysisScheduleSO();
                search.listHisHemodialysisScheduleExpression.Add(o => (!o.IS_DELETE.HasValue || o.IS_DELETE.Value != 1)
                    && o.ROOM_ID == roomId && o.SCHEDULE_DATE == scheduleDate);
                return DAOWorker.HisHemodialysisScheduleDAO.Get(search, param) ?? new List<HIS_HEMODIALYSIS_SCHEDULE>();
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
