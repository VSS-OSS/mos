using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    public class HisSupportRequestCmtFilterQuery : HisSupportRequestCmtFilter
    {
        public HisSupportRequestCmtFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST_CMT, bool>>> listHisSupportRequestCmtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST_CMT, bool>>>();

        

        internal HisSupportRequestCmtSO Query()
        {
            HisSupportRequestCmtSO search = new HisSupportRequestCmtSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisSupportRequestCmtExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisSupportRequestCmtExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisSupportRequestCmtExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisSupportRequestCmtExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.SUPPORT_REQUEST_ID.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.SUPPORT_REQUEST_ID == this.SUPPORT_REQUEST_ID.Value);
                }
                if (this.SUPPORT_REQUEST_IDs != null)
                {
                    listHisSupportRequestCmtExpression.Add(o => this.SUPPORT_REQUEST_IDs.Contains(o.SUPPORT_REQUEST_ID));
                }
                if (this.CMT_TYPE.HasValue)
                {
                    listHisSupportRequestCmtExpression.Add(o => o.CMT_TYPE == this.CMT_TYPE.Value);
                }
                if (!String.IsNullOrWhiteSpace(this.CMT_LOGINNAME__EXACT))
                {
                    listHisSupportRequestCmtExpression.Add(o => o.CMT_LOGINNAME == this.CMT_LOGINNAME__EXACT);
                }
                
                search.listHisSupportRequestCmtExpression.AddRange(listHisSupportRequestCmtExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisSupportRequestCmtExpression.Clear();
                search.listHisSupportRequestCmtExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
