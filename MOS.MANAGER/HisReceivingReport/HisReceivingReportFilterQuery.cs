using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingReport
{
    public class HisReceivingReportFilterQuery : HisReceivingReportFilter
    {
        public HisReceivingReportFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_RECEIVING_REPORT, bool>>> listHisReceivingReportExpression = new List<System.Linq.Expressions.Expression<Func<HIS_RECEIVING_REPORT, bool>>>();

        

        internal HisReceivingReportSO Query()
        {
            HisReceivingReportSO search = new HisReceivingReportSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisReceivingReportExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisReceivingReportExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisReceivingReportExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisReceivingReportExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisReceivingReportExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisReceivingReportExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisReceivingReportExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisReceivingReportExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisReceivingReportExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisReceivingReportExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisReceivingReportExpression.Add(o =>
                        o.RECEIVING_REPORT.ToLower().Contains(this.KEY_WORD)
                        || o.REPORT_ID.ToLower().Contains(this.KEY_WORD));
                }
                search.listHisReceivingReportExpression.AddRange(listHisReceivingReportExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisReceivingReportExpression.Clear();
                search.listHisReceivingReportExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
