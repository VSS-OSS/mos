using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    public class HisSupportRequestFilterQuery : HisSupportRequestFilter
    {
        public HisSupportRequestFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST, bool>>> listHisSupportRequestExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST, bool>>>();

        

        internal HisSupportRequestSO Query()
        {
            HisSupportRequestSO search = new HisSupportRequestSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisSupportRequestExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisSupportRequestExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisSupportRequestExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisSupportRequestExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (!String.IsNullOrWhiteSpace(this.SUPPORT_REQUEST_CODE__EXACT))
                {
                    listHisSupportRequestExpression.Add(o => o.SUPPORT_REQUEST_CODE == this.SUPPORT_REQUEST_CODE__EXACT);
                }
                if (this.SUPPORT_REQUEST_STT.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.SUPPORT_REQUEST_STT == this.SUPPORT_REQUEST_STT.Value);
                }
                if (this.SUPPORT_REQUEST_STTs != null)
                {
                    listHisSupportRequestExpression.Add(o => this.SUPPORT_REQUEST_STTs.Contains(o.SUPPORT_REQUEST_STT));
                }
                if (!String.IsNullOrWhiteSpace(this.REQUEST_LOGINNAME__EXACT))
                {
                    listHisSupportRequestExpression.Add(o => o.REQUEST_LOGINNAME == this.REQUEST_LOGINNAME__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.RECEIVE_LOGINNAME__EXACT))
                {
                    listHisSupportRequestExpression.Add(o => o.RECEIVE_LOGINNAME == this.RECEIVE_LOGINNAME__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.ASSIGNEE_LOGINNAME__EXACT))
                {
                    listHisSupportRequestExpression.Add(o => o.ASSIGNEE_LOGINNAME == this.ASSIGNEE_LOGINNAME__EXACT);
                }
                if (this.REQUEST_TIME_FROM.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.REQUEST_TIME >= this.REQUEST_TIME_FROM.Value);
                }
                if (this.REQUEST_TIME_TO.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.REQUEST_TIME <= this.REQUEST_TIME_TO.Value);
                }
                if (this.REQUEST_DEPARTMENT_ID.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.REQUEST_DEPARTMENT_ID == this.REQUEST_DEPARTMENT_ID.Value);
                }
                if (this.BRANCH_ID.HasValue)
                {
                    listHisSupportRequestExpression.Add(o => o.BRANCH_ID == this.BRANCH_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisSupportRequestExpression.Add(o =>
                        o.SUPPORT_REQUEST_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.TITLE.ToLower().Contains(this.KEY_WORD) ||
                        o.CONTENT.ToLower().Contains(this.KEY_WORD)
                        );
                }
                
                search.listHisSupportRequestExpression.AddRange(listHisSupportRequestExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisSupportRequestExpression.Clear();
                search.listHisSupportRequestExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
