using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    public class HisHolidayPoliciesViewFilterQuery : HisHolidayPoliciesViewFilter
    {
        public HisHolidayPoliciesViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_HOLIDAY_POLICIES, bool>>> listVHisHolidayPoliciesExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_HOLIDAY_POLICIES, bool>>>();

        

        internal HisHolidayPoliciesSO Query()
        {
            HisHolidayPoliciesSO search = new HisHolidayPoliciesSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisHolidayPoliciesExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.PATIENT_TYPE_ID.HasValue)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.PATIENT_TYPE_ID.Value == this.PATIENT_TYPE_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.PATIENT_TYPE_CODE))
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.PATIENT_TYPE_CODE == this.PATIENT_TYPE_CODE);
                }
				if (this.IS_WARNING_DEPOSIT_SERVICE)
                {
                    listVHisHolidayPoliciesExpression.Add(o => o.IS_WARNING_DEPOSIT_SERVICE == 1);
                }
                search.listVHisHolidayPoliciesExpression.AddRange(listVHisHolidayPoliciesExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisHolidayPoliciesExpression.Clear();
                search.listVHisHolidayPoliciesExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
