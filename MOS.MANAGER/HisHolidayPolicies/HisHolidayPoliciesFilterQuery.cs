using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    public class HisHolidayPoliciesFilterQuery : HisHolidayPoliciesFilter
    {
        public HisHolidayPoliciesFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_HOLIDAY_POLICIES, bool>>> listHisHolidayPoliciesExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HOLIDAY_POLICIES, bool>>>();

        

        internal HisHolidayPoliciesSO Query()
        {
            HisHolidayPoliciesSO search = new HisHolidayPoliciesSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisHolidayPoliciesExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisHolidayPoliciesExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisHolidayPoliciesExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisHolidayPoliciesExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.DAY_OF_WEEK.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.DAY_OF_WEEK.Value == this.DAY_OF_WEEK.Value);
                }
                if (this.DAY_OF_YEAR.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.DAY_OF_YEAR.Value == this.DAY_OF_YEAR.Value);
                }
                if (this.HOLIDAY.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.HOLIDAY.Value == this.HOLIDAY.Value);
                }
                if (this.HOLIDAY_POLICIES_TYPE.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.HOLIDAY_POLICIES_TYPE.Value == this.HOLIDAY_POLICIES_TYPE.Value);
                }
                if (this.PATIENT_TYPE_ID.HasValue)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.PATIENT_TYPE_ID.Value == this.PATIENT_TYPE_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.HOLIDAY_POLICIES_CODE))
                {
                    listHisHolidayPoliciesExpression.Add(o => o.HOLIDAY_POLICIES_CODE == this.HOLIDAY_POLICIES_CODE);
                }
				if (this.IS_WARNING_DEPOSIT_SERVICE)
                {
                    listHisHolidayPoliciesExpression.Add(o => o.IS_WARNING_DEPOSIT_SERVICE == 1);
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisHolidayPoliciesExpression.Add(o => o.HOLIDAY_POLICIES_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.HOLIDAY_POLICIES_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD));
                }

                search.listHisHolidayPoliciesExpression.AddRange(listHisHolidayPoliciesExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisHolidayPoliciesExpression.Clear();
                search.listHisHolidayPoliciesExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
