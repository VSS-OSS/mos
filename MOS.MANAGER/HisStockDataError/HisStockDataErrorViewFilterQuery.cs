using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisStockDataError
{
    public class HisStockDataErrorViewFilterQuery : HisStockDataErrorViewFilter
    {
        public HisStockDataErrorViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_STOCK_DATA_ERROR, bool>>> listVHisStockDataErrorExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_STOCK_DATA_ERROR, bool>>>();

        

        internal HisStockDataErrorSO Query()
        {
            HisStockDataErrorSO search = new HisStockDataErrorSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisStockDataErrorExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisStockDataErrorExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisStockDataErrorExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisStockDataErrorExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisStockDataErrorExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisStockDataErrorExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisStockDataErrorExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisStockDataErrorExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisStockDataErrorExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisStockDataErrorExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.Trim().ToLower();
                    listVHisStockDataErrorExpression.Add(o =>
                        o.MEDICINE_TYPE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.MATERIAL_TYPE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.MATERIAL_TYPE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.MEDICINE_TYPE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.PACKAGE_CODE.ToLower().Contains(this.KEY_WORD) 
                        );
                }
                if (this.IS_PROCESSED.HasValue)
                {
                    if (this.IS_PROCESSED.Value)
                    {
                        listVHisStockDataErrorExpression.Add(o => o.IS_PROCESSED == Constant.IS_TRUE);
                    }
                    else
                    {
                        listVHisStockDataErrorExpression.Add(o => o.IS_PROCESSED == null || o.IS_PROCESSED != Constant.IS_TRUE);
                    }
                }
                if (this.GET_LASTEST_DATE.HasValue && this.GET_LASTEST_DATE.Value)
                {
                    if (this.CREATE_DATE.HasValue)
                    {
                        listVHisStockDataErrorExpression.Add(o => o.VIR_CREATE_DATE == this.CREATE_DATE);
                    }
                }
                search.listVHisStockDataErrorExpression.AddRange(listVHisStockDataErrorExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisStockDataErrorExpression.Clear();
                search.listVHisStockDataErrorExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
