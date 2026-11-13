using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestFile
{
    public class HisSupportRequestFileFilterQuery : HisSupportRequestFileFilter
    {
        public HisSupportRequestFileFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST_FILE, bool>>> listHisSupportRequestFileExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPORT_REQUEST_FILE, bool>>>();

        

        internal HisSupportRequestFileSO Query()
        {
            HisSupportRequestFileSO search = new HisSupportRequestFileSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisSupportRequestFileExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisSupportRequestFileExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisSupportRequestFileExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisSupportRequestFileExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.SUPPORT_REQUEST_ID.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.SUPPORT_REQUEST_ID == this.SUPPORT_REQUEST_ID.Value);
                }
                if (this.SUPPORT_REQUEST_IDs != null)
                {
                    listHisSupportRequestFileExpression.Add(o => this.SUPPORT_REQUEST_IDs.Contains(o.SUPPORT_REQUEST_ID));
                }
                if (this.FILE_KIND.HasValue)
                {
                    listHisSupportRequestFileExpression.Add(o => o.FILE_KIND == this.FILE_KIND.Value);
                }
                
                search.listHisSupportRequestFileExpression.AddRange(listHisSupportRequestFileExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisSupportRequestFileExpression.Clear();
                search.listHisSupportRequestFileExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
