using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProductInfo
{
    public class HisProductInfoFilterQuery : HisProductInfoFilter
    {
        public HisProductInfoFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_PRODUCT_INFO, bool>>> listHisProductInfoExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PRODUCT_INFO, bool>>>();

        

        internal HisProductInfoSO Query()
        {
            HisProductInfoSO search = new HisProductInfoSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisProductInfoExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisProductInfoExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisProductInfoExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisProductInfoExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.MEDICINE_TYPE_ID.HasValue)
                {
                    listHisProductInfoExpression.Add(o => o.MEDICINE_TYPE_ID == this.MEDICINE_TYPE_ID.Value);
                }
                if (this.MEDICINE_TYPE_IDs != null && this.MEDICINE_TYPE_IDs.Count > 0)
                {
                    listHisProductInfoExpression.Add(o => o.MEDICINE_TYPE_ID.HasValue && this.MEDICINE_TYPE_IDs.Contains(o.MEDICINE_TYPE_ID.Value));
                }
                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisProductInfoExpression.Add(o => o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        ||o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.PRODUCT_INFO.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listHisProductInfoExpression.AddRange(listHisProductInfoExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisProductInfoExpression.Clear();
                search.listHisProductInfoExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
