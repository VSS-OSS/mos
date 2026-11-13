using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSourceDt
{
    public class HisCustomerSourceDtFilterQuery : HisCustomerSourceDtFilter
    {
        public HisCustomerSourceDtFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE_DT, bool>>> listHisCustomerSourceDtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE_DT, bool>>>();

        

        internal HisCustomerSourceDtSO Query()
        {
            HisCustomerSourceDtSO search = new HisCustomerSourceDtSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisCustomerSourceDtExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisCustomerSourceDtExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisCustomerSourceDtExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisCustomerSourceDtExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisCustomerSourceDtExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisCustomerSourceDtExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisCustomerSourceDtExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisCustomerSourceDtExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisCustomerSourceDtExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisCustomerSourceDtExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisCustomerSourceDtExpression.Add(o => o.LOGINNAME.ToLower().Contains(this.KEY_WORD) || o.USERNAME.ToLower().Contains(this.KEY_WORD));
                }
                search.listHisCustomerSourceDtExpression.AddRange(listHisCustomerSourceDtExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisCustomerSourceDtExpression.Clear();
                search.listHisCustomerSourceDtExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
