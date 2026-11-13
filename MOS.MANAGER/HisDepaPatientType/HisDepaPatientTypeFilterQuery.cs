using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepaPatientType
{
    public class HisDepaPatientTypeFilterQuery : HisDepaPatientTypeFilter
    {
        public HisDepaPatientTypeFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_DEPA_PATIENT_TYPE, bool>>> listHisDepaPatientTypeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DEPA_PATIENT_TYPE, bool>>>();



        internal HisDepaPatientTypeSO Query()
        {
            HisDepaPatientTypeSO search = new HisDepaPatientTypeSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listHisDepaPatientTypeExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisDepaPatientTypeExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisDepaPatientTypeExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisDepaPatientTypeExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.PATIENT_TYPE_ID.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.PATIENT_TYPE_ID.HasValue && o.PATIENT_TYPE_ID.Value == this.PATIENT_TYPE_ID.Value);
                }
                if (this.PATIENT_TYPE_IDs != null)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.PATIENT_TYPE_ID.HasValue && this.PATIENT_TYPE_IDs.Contains(o.PATIENT_TYPE_ID.Value));
                }
                if (this.DEPARTMENT_ID.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.DEPARTMENT_ID.HasValue && o.DEPARTMENT_ID.Value == this.DEPARTMENT_ID.Value);
                }
                if (this.DEPARTMENT_IDs != null && this.DEPARTMENT_IDs.Count > 0)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.DEPARTMENT_ID.HasValue && this.DEPARTMENT_IDs.Contains(o.DEPARTMENT_ID.Value));
                }
                if (this.SERVICE_ID.HasValue)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.SERVICE_ID.HasValue && o.SERVICE_ID.Value == this.SERVICE_ID.Value);
                }

                if (this.SERVICE_IDs != null && this.SERVICE_IDs.Count > 0)
                {
                    listHisDepaPatientTypeExpression.Add(o => o.SERVICE_ID.HasValue && this.SERVICE_IDs.Contains(o.SERVICE_ID.Value));
                }
                search.listHisDepaPatientTypeExpression.AddRange(listHisDepaPatientTypeExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisDepaPatientTypeExpression.Clear();
                search.listHisDepaPatientTypeExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
