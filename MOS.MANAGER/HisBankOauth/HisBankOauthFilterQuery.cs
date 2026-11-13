using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBankOauth
{
    public class HisBankOauthFilterQuery : HisBankOauthFilter
    {
        public HisBankOauthFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_BANK_OAUTH, bool>>> listHisBankOauthExpression = new List<System.Linq.Expressions.Expression<Func<HIS_BANK_OAUTH, bool>>>();



        internal HisBankOauthSO Query()
        {
            HisBankOauthSO search = new HisBankOauthSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listHisBankOauthExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisBankOauthExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisBankOauthExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisBankOauthExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (!String.IsNullOrEmpty(this.LOGINNAME__EXACT))
                {
                    listHisBankOauthExpression.Add(o => o.LOGINNAME == this.LOGINNAME__EXACT);
                }

                if (!String.IsNullOrEmpty(this.BANK_CODE__EXACT))
                {
                    listHisBankOauthExpression.Add(o => o.BANK_CODE == this.BANK_CODE__EXACT);
                }

                if (this.ACCESS_TOKEN_EXPIRY_FROM.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.ACCESS_TOKEN_EXPIRY.Value >= this.ACCESS_TOKEN_EXPIRY_FROM.Value);
                }
                if (this.ACCESS_TOKEN_EXPIRY_TO.HasValue)
                {
                    listHisBankOauthExpression.Add(o => o.ACCESS_TOKEN_EXPIRY.Value <= this.ACCESS_TOKEN_EXPIRY_TO.Value);
                }

                search.listHisBankOauthExpression.AddRange(listHisBankOauthExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisBankOauthExpression.Clear();
                search.listHisBankOauthExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
