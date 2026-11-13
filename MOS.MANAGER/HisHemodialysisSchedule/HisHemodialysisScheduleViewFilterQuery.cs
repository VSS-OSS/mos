using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    public class HisHemodialysisScheduleViewFilterQuery : HisHemodialysisScheduleViewFilter
    {
        public HisHemodialysisScheduleViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_HEMODIALYSIS_SCHEDULE, bool>>> listVHisHemodialysisScheduleExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_HEMODIALYSIS_SCHEDULE, bool>>>();

        

        internal HisHemodialysisScheduleSO Query()
        {
            HisHemodialysisScheduleSO search = new HisHemodialysisScheduleSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                #region V_HisHemodialysisSchedule
                if (this.KIDNEY_SHIFT.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.KIDNEY_SHIFT == this.KIDNEY_SHIFT.Value);
                }
                if (this.KIDNEY_SHIFTs != null)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.KIDNEY_SHIFT.HasValue && this.KIDNEY_SHIFTs.Contains(o.KIDNEY_SHIFT.Value));
                }
                if (this.ROOM_ID.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.ROOM_ID == this.ROOM_ID.Value);
                }
                if (this.ROOM_IDs != null)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.ROOM_ID.HasValue && this.ROOM_IDs.Contains(o.ROOM_ID.Value));
                }
                if (this.SCHEDULE_DATE.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.SCHEDULE_DATE == this.SCHEDULE_DATE.Value);
                }
                if (this.SCHEDULE_DATEs != null)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.SCHEDULE_DATE.HasValue && this.SCHEDULE_DATEs.Contains(o.SCHEDULE_DATE.Value));
                }
                if (this.SCHEDULE_DATE_FROM.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.SCHEDULE_DATE.HasValue && o.SCHEDULE_DATE.Value >= this.SCHEDULE_DATE_FROM.Value);
                }
                if (this.SCHEDULE_DATE_TO.HasValue)
                {
                    listVHisHemodialysisScheduleExpression.Add(o => o.SCHEDULE_DATE.HasValue && o.SCHEDULE_DATE.Value <= this.SCHEDULE_DATE_TO.Value);
                }
                //Tim kiem theo tu khoa: ten benh nhan, ma benh nhan, ma dieu tri
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    string keyword = this.KEY_WORD.ToLower().Trim();
                    listVHisHemodialysisScheduleExpression.Add(o =>
                        o.TDL_PATIENT_NAME.ToLower().Contains(keyword)
                        || o.TDL_PATIENT_CODE.ToLower().Contains(keyword)
                        || o.TDL_TREATMENT_CODE.ToLower().Contains(keyword)
                        );
                }
                #endregion

                search.listVHisHemodialysisScheduleExpression.AddRange(listVHisHemodialysisScheduleExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisHemodialysisScheduleExpression.Clear();
                search.listVHisHemodialysisScheduleExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
