using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPayFormBankFee
{
    public class HisPayFormBankFeeFilterQuery : HisPayFormBankFeeFilter
    {
        public HisPayFormBankFeeFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_PAY_FORM_BANK_FEE, bool>>> listHisPayFormBankFeeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PAY_FORM_BANK_FEE, bool>>>();

        

        internal HisPayFormBankFeeSO Query()
        {
            HisPayFormBankFeeSO search = new HisPayFormBankFeeSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisPayFormBankFeeExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisPayFormBankFeeExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisPayFormBankFeeExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisPayFormBankFeeExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.PAY_FORM_ID.HasValue)
                {
                    listHisPayFormBankFeeExpression.Add(o => o.PAY_FORM_ID == this.PAY_FORM_ID.Value);
                }
                
                search.listHisPayFormBankFeeExpression.AddRange(listHisPayFormBankFeeExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisPayFormBankFeeExpression.Clear();
                search.listHisPayFormBankFeeExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
