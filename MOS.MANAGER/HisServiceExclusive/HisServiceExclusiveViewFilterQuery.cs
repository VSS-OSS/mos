using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceExclusive
{
    public class HisServiceExclusiveViewFilterQuery : HisServiceExclusiveViewFilter
    {
        public HisServiceExclusiveViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_SERVICE_EXCLUSIVE, bool>>> listVHisServiceExclusiveExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERVICE_EXCLUSIVE, bool>>>();

        

        internal HisServiceExclusiveSO Query()
        {
            HisServiceExclusiveSO search = new HisServiceExclusiveSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisServiceExclusiveExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisServiceExclusiveExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisServiceExclusiveExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisServiceExclusiveExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                if (this.IDs != null)
                {
                    listVHisServiceExclusiveExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion

                if (this.SERVICE_ID.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.SERVICE_ID == this.SERVICE_ID.Value);
                }
                if (this.SERVICE_IDs != null)
                {
                    listVHisServiceExclusiveExpression.Add(o => this.SERVICE_IDs.Contains(o.SERVICE_ID));
                }
                if (this.EXCLUSIVE_ID.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.EXCLUSIVE_ID == this.EXCLUSIVE_ID.Value);
                }
                if (this.EXCLUSIVE_IDs != null)
                {
                    listVHisServiceExclusiveExpression.Add(o => this.EXCLUSIVE_IDs.Contains(o.EXCLUSIVE_ID));
                }
                if (this.SERVICE_ID__OR__EXCLUSIVE_ID.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.SERVICE_ID == this.SERVICE_ID__OR__EXCLUSIVE_ID.Value || o.EXCLUSIVE_ID == this.SERVICE_ID__OR__EXCLUSIVE_ID.Value);
                }
                if (this.SERVICE_ID__OR__EXCLUSIVE_IDs != null)
                {
                    listVHisServiceExclusiveExpression.Add(o => this.SERVICE_ID__OR__EXCLUSIVE_IDs.Contains(o.SERVICE_ID) || this.SERVICE_ID__OR__EXCLUSIVE_IDs.Contains(o.EXCLUSIVE_ID));
                }
                if (this.HANDLE_TYPE_ID.HasValue)
                {
                    listVHisServiceExclusiveExpression.Add(o => o.HANDLE_TYPE_ID == this.HANDLE_TYPE_ID.Value);
                }
                if (this.HANDLE_TYPE_IDs != null)
                {
                    listVHisServiceExclusiveExpression.Add(o => this.HANDLE_TYPE_IDs.Contains(o.HANDLE_TYPE_ID));
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisServiceExclusiveExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.EXCLUSIVE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.EXCLUSIVE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.EXCLUSIVE_TYPE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.EXCLUSIVE_TYPE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.SERVICE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.SERVICE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.SERVICE_TYPE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.SERVICE_TYPE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        (o.NOTE != null && o.NOTE.ToLower().Contains(this.KEY_WORD))
                        );
                }

                search.listVHisServiceExclusiveExpression.AddRange(listVHisServiceExclusiveExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisServiceExclusiveExpression.Clear();
                search.listVHisServiceExclusiveExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
