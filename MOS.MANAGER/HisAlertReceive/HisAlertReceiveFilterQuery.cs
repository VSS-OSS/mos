using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertReceive
{
    public class HisAlertReceiveFilterQuery : HisAlertReceiveFilter
    {
        public HisAlertReceiveFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_ALERT_RECEIVE, bool>>> listHisAlertReceiveExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ALERT_RECEIVE, bool>>>();

        

        internal HisAlertReceiveSO Query()
        {
            HisAlertReceiveSO search = new HisAlertReceiveSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisAlertReceiveExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisAlertReceiveExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisAlertReceiveExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisAlertReceiveExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.DEPARTMENT_ID.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value);
                }
                if (this.DEPARTMENT_IDs != null && this.DEPARTMENT_IDs.Count > 0)
                {
                    listHisAlertReceiveExpression.Add(o => o.DEPARTMENT_ID.HasValue && this.DEPARTMENT_IDs.Contains(o.DEPARTMENT_ID.Value));
                }
                if (this.ALERT_ID.HasValue)
                {
                    listHisAlertReceiveExpression.Add(o => o.ALERT_ID == this.ALERT_ID.Value);
                }
                if (this.ALERT_IDs != null && this.ALERT_IDs.Count > 0)
                {
                    listHisAlertReceiveExpression.Add(o => this.ALERT_IDs.Contains(o.ALERT_ID));
                }
                search.listHisAlertReceiveExpression.AddRange(listHisAlertReceiveExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisAlertReceiveExpression.Clear();
                search.listHisAlertReceiveExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
