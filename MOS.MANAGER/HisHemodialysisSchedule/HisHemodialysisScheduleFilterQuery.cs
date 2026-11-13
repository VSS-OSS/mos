using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    public class HisHemodialysisScheduleFilterQuery : HisHemodialysisScheduleFilter
    {
        public HisHemodialysisScheduleFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_HEMODIALYSIS_SCHEDULE, bool>>> listHisHemodialysisScheduleExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HEMODIALYSIS_SCHEDULE, bool>>>();

        

        internal HisHemodialysisScheduleSO Query()
        {
            HisHemodialysisScheduleSO search = new HisHemodialysisScheduleSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisHemodialysisScheduleExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                #region HisHemodialysisSchedule
                if (this.KIDNEY_SHIFT.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.KIDNEY_SHIFT == this.KIDNEY_SHIFT.Value);
                }
                if (this.KIDNEY_SHIFTs != null)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.KIDNEY_SHIFT.HasValue && this.KIDNEY_SHIFTs.Contains(o.KIDNEY_SHIFT.Value));
                }
                if (this.ROOM_ID.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.ROOM_ID == this.ROOM_ID.Value);
                }
                if (this.ROOM_IDs != null)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.ROOM_ID.HasValue && this.ROOM_IDs.Contains(o.ROOM_ID.Value));
                }
                if (this.SCHEDULE_DATE.HasValue)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.SCHEDULE_DATE == this.SCHEDULE_DATE.Value);
                }
                if (this.SCHEDULE_DATEs != null)
                {
                    listHisHemodialysisScheduleExpression.Add(o => o.SCHEDULE_DATE.HasValue && this.SCHEDULE_DATEs.Contains(o.SCHEDULE_DATE.Value));
                }
                #endregion

                search.listHisHemodialysisScheduleExpression.AddRange(listHisHemodialysisScheduleExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisHemodialysisScheduleExpression.Clear();
                search.listHisHemodialysisScheduleExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
