using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSource
{
    public class HisCustomerSourceFilterQuery : HisCustomerSourceFilter
    {
        public HisCustomerSourceFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE, bool>>> listHisCustomerSourceExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CUSTOMER_SOURCE, bool>>>();

        

        internal HisCustomerSourceSO Query()
        {
            HisCustomerSourceSO search = new HisCustomerSourceSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisCustomerSourceExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisCustomerSourceExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisCustomerSourceExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisCustomerSourceExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisCustomerSourceExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisCustomerSourceExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisCustomerSourceExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisCustomerSourceExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisCustomerSourceExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisCustomerSourceExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisCustomerSourceExpression.Add(o =>
                        o.CUSTOMER_SOURCE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.CUSTOMER_SOURCE_NAME.ToLower().Contains(this.KEY_WORD) 
                        );
                }
                search.listHisCustomerSourceExpression.AddRange(listHisCustomerSourceExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisCustomerSourceExpression.Clear();
                search.listHisCustomerSourceExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
