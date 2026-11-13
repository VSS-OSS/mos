using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientBankAccount
{
    public class HisPatientBankAccountViewFilterQuery : HisPatientBankAccountViewFilter
    {
        public HisPatientBankAccountViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_BANK_ACCOUNT, bool>>> listVHisPatientBankAccountExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_BANK_ACCOUNT, bool>>>();

        

        internal HisPatientBankAccountSO Query()
        {
            HisPatientBankAccountSO search = new HisPatientBankAccountSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisPatientBankAccountExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisPatientBankAccountExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisPatientBankAccountExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisPatientBankAccountExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.PATIENT_ID.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.PATIENT_ID == this.PATIENT_ID);
                }
                if (this.PAYEE_BANK_ID.HasValue)
                {
                    listVHisPatientBankAccountExpression.Add(o => o.PAYEE_BANK_ID == this.PAYEE_BANK_ID);
                }

                #region bo sung dieu kien loc mac dinh tranh cao tai he thong
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listVHisPatientBankAccountExpression) && !ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(search.listVHisPatientBankAccountExpression))
                {
                    listVHisPatientBankAccountExpression.Add(o => o.ID == NEGATIVE_ID);
                }
                #endregion
                search.listVHisPatientBankAccountExpression.AddRange(listVHisPatientBankAccountExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisPatientBankAccountExpression.Clear();
                search.listVHisPatientBankAccountExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
