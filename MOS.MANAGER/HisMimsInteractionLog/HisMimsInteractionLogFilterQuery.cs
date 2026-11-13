using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    public class HisMimsInteractionLogFilterQuery : HisMimsInteractionLogFilter
    {
        public HisMimsInteractionLogFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_MIMS_INTERACTION_LOG, bool>>> listHisMimsInteractionLogExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MIMS_INTERACTION_LOG, bool>>>();

        

        internal HisMimsInteractionLogSO Query()
        {
            HisMimsInteractionLogSO search = new HisMimsInteractionLogSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisMimsInteractionLogExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisMimsInteractionLogExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisMimsInteractionLogExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisMimsInteractionLogExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisMimsInteractionLogExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisMimsInteractionLogExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisMimsInteractionLogExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisMimsInteractionLogExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisMimsInteractionLogExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisMimsInteractionLogExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listHisMimsInteractionLogExpression.AddRange(listHisMimsInteractionLogExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisMimsInteractionLogExpression.Clear();
                search.listHisMimsInteractionLogExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
