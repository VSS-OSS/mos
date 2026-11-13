using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAtcGroup
{
    public class HisAtcGroupFilterQuery : HisAtcGroupFilter
    {
        public HisAtcGroupFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_ATC_GROUP, bool>>> listHisAtcGroupExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ATC_GROUP, bool>>>();

        

        internal HisAtcGroupSO Query()
        {
            HisAtcGroupSO search = new HisAtcGroupSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisAtcGroupExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisAtcGroupExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisAtcGroupExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisAtcGroupExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisAtcGroupExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisAtcGroupExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisAtcGroupExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisAtcGroupExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisAtcGroupExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisAtcGroupExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrWhiteSpace(this.ATC_GROUP_CODE))
                {
                    listHisAtcGroupExpression.Add(o => o.ATC_GROUP_CODE == this.ATC_GROUP_CODE);
                }
                if (!String.IsNullOrWhiteSpace(this.ATC_GROUP_NAME))
                {
                    listHisAtcGroupExpression.Add(o => o.ATC_GROUP_NAME == this.ATC_GROUP_NAME);
                }
                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisAtcGroupExpression.Add(o => o.ATC_GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ATC_GROUP_NAME.ToLower().Contains(this.KEY_WORD));
                }
                search.listHisAtcGroupExpression.AddRange(listHisAtcGroupExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisAtcGroupExpression.Clear();
                search.listHisAtcGroupExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
