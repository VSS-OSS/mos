using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    public class HisFundAllocationViewFilterQuery : HisFundAllocationViewFilter
    {
        public HisFundAllocationViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_FUND_ALLOCATION, bool>>> listVHisFundAllocationExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_FUND_ALLOCATION, bool>>>();

        

        internal HisFundAllocationSO Query()
        {
            HisFundAllocationSO search = new HisFundAllocationSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisFundAllocationExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisFundAllocationExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisFundAllocationExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisFundAllocationExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.TREATMENT_ID.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null)
                {
                    listVHisFundAllocationExpression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID));
                }
                if (this.FUND_ID.HasValue)
                {
                    listVHisFundAllocationExpression.Add(o => o.FUND_ID == this.FUND_ID.Value);
                }
                if (this.IS_CURRENT.HasValue && this.IS_CURRENT.Value)
                {
                    listVHisFundAllocationExpression.Add(o => o.IS_CURRENT == Constant.IS_TRUE);
                }
                if (this.IS_CURRENT.HasValue && !this.IS_CURRENT.Value)
                {
                    listVHisFundAllocationExpression.Add(o => !o.IS_CURRENT.HasValue || o.IS_CURRENT != Constant.IS_TRUE);
                }
                if (this.IS_FINISH.HasValue && this.IS_FINISH.Value)
                {
                    listVHisFundAllocationExpression.Add(o => o.IS_FINISH == Constant.IS_TRUE);
                }
                if (this.IS_FINISH.HasValue && !this.IS_FINISH.Value)
                {
                    listVHisFundAllocationExpression.Add(o => !o.IS_FINISH.HasValue || o.IS_FINISH != Constant.IS_TRUE);
                }
                if (this.IS_COST_CHANGED.HasValue && this.IS_COST_CHANGED.Value)
                {
                    listVHisFundAllocationExpression.Add(o => o.IS_COST_CHANGED == Constant.IS_TRUE);
                }
                if (this.IS_COST_CHANGED.HasValue && !this.IS_COST_CHANGED.Value)
                {
                    listVHisFundAllocationExpression.Add(o => !o.IS_COST_CHANGED.HasValue || o.IS_COST_CHANGED != Constant.IS_TRUE);
                }
                
                search.listVHisFundAllocationExpression.AddRange(listVHisFundAllocationExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisFundAllocationExpression.Clear();
                search.listVHisFundAllocationExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
