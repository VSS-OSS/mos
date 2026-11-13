using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    public class HisMimsInteractionLogViewFilterQuery : HisMimsInteractionLogViewFilter
    {
        public HisMimsInteractionLogViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_INTERACTION_LOG, bool>>> listVHisMimsInteractionLogExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_INTERACTION_LOG, bool>>>();

        

        internal HisMimsInteractionLogSO Query()
        {
            HisMimsInteractionLogSO search = new HisMimsInteractionLogSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisMimsInteractionLogExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisMimsInteractionLogExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listVHisMimsInteractionLogExpression.AddRange(listVHisMimsInteractionLogExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisMimsInteractionLogExpression.Clear();
                search.listVHisMimsInteractionLogExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
