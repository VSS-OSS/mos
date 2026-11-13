using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertDepartment
{
    public class HisAlertDepartmentFilterQuery : HisAlertDepartmentFilter
    {
        public HisAlertDepartmentFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_ALERT_DEPARTMENT, bool>>> listHisAlertDepartmentExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ALERT_DEPARTMENT, bool>>>();

        

        internal HisAlertDepartmentSO Query()
        {
            HisAlertDepartmentSO search = new HisAlertDepartmentSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisAlertDepartmentExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisAlertDepartmentExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisAlertDepartmentExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisAlertDepartmentExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.DEPARTMENT_ID.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value);
                }
                if (this.DEPARTMENT_IDs != null && this.DEPARTMENT_IDs.Count > 0)
                {
                    listHisAlertDepartmentExpression.Add(o => this.DEPARTMENT_IDs.Contains(o.DEPARTMENT_ID));
                }
                if (this.RECEIVE_DEPARTMENT_ID.HasValue)
                {
                    listHisAlertDepartmentExpression.Add(o => o.RECEIVE_DEPARTMENT_ID == this.RECEIVE_DEPARTMENT_ID.Value);
                }
                if (this.RECEIVE_DEPARTMENT_IDs != null && this.RECEIVE_DEPARTMENT_IDs.Count > 0)
                {
                    listHisAlertDepartmentExpression.Add(o =>this.RECEIVE_DEPARTMENT_IDs.Contains(o.RECEIVE_DEPARTMENT_ID));
                }

                search.listHisAlertDepartmentExpression.AddRange(listHisAlertDepartmentExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisAlertDepartmentExpression.Clear();
                search.listHisAlertDepartmentExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
