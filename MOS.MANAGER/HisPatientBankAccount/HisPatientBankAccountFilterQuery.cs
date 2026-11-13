using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientBankAccount
{
    public class HisPatientBankAccountFilterQuery : HisPatientBankAccountFilter
    {
        public HisPatientBankAccountFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_BANK_ACCOUNT, bool>>> listHisPatientBankAccountExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_BANK_ACCOUNT, bool>>>();

        

        internal HisPatientBankAccountSO Query()
        {
            HisPatientBankAccountSO search = new HisPatientBankAccountSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisPatientBankAccountExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisPatientBankAccountExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisPatientBankAccountExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisPatientBankAccountExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.PATIENT_ID.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.PATIENT_ID == this.PATIENT_ID);
                }
                if (this.PAYEE_BANK_ID.HasValue)
                {
                    listHisPatientBankAccountExpression.Add(o => o.PAYEE_BANK_ID == this.PAYEE_BANK_ID);
                }
                search.listHisPatientBankAccountExpression.AddRange(listHisPatientBankAccountExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisPatientBankAccountExpression.Clear();
                search.listHisPatientBankAccountExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
