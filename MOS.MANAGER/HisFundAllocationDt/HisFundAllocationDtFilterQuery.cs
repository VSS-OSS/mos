using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocationDt
{
    public class HisFundAllocationDtFilterQuery : HisFundAllocationDtFilter
    {
        public HisFundAllocationDtFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_FUND_ALLOCATION_DT, bool>>> listHisFundAllocationDtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_FUND_ALLOCATION_DT, bool>>>();

        

        internal HisFundAllocationDtSO Query()
        {
            HisFundAllocationDtSO search = new HisFundAllocationDtSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisFundAllocationDtExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisFundAllocationDtExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisFundAllocationDtExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisFundAllocationDtExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.FUND_ALLOCATION_ID.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.FUND_ALLOCATION_ID == this.FUND_ALLOCATION_ID.Value);
                }
                if (this.FUND_ALLOCATION_IDs != null)
                {
                    listHisFundAllocationDtExpression.Add(o => this.FUND_ALLOCATION_IDs.Contains(o.FUND_ALLOCATION_ID));
                }
                if (this.SERE_SERV_ID.HasValue)
                {
                    listHisFundAllocationDtExpression.Add(o => o.SERE_SERV_ID == this.SERE_SERV_ID.Value);
                }
                if (this.SERE_SERV_IDs != null)
                {
                    listHisFundAllocationDtExpression.Add(o => this.SERE_SERV_IDs.Contains(o.SERE_SERV_ID));
                }
                
                search.listHisFundAllocationDtExpression.AddRange(listHisFundAllocationDtExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisFundAllocationDtExpression.Clear();
                search.listHisFundAllocationDtExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
