using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrder
{
    public class HisSupplyOrderViewFilterQuery : HisSupplyOrderViewFilter
    {
        public HisSupplyOrderViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_SUPPLY_ORDER, bool>>> listVHisSupplyOrderExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SUPPLY_ORDER, bool>>>();

        

        internal HisSupplyOrderSO Query()
        {
            HisSupplyOrderSO search = new HisSupplyOrderSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisSupplyOrderExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisSupplyOrderExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisSupplyOrderExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisSupplyOrderExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.MEDI_STOCK_ID.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.MEDI_STOCK_ID == this.MEDI_STOCK_ID.Value);
                }
                if (this.MEDI_STOCK_IDs != null)
                {
                    listVHisSupplyOrderExpression.Add(o => this.MEDI_STOCK_IDs.Contains(o.MEDI_STOCK_ID));
                }
                if (this.SUPPLIER_ID.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.SUPPLIER_ID == this.SUPPLIER_ID.Value);
                }
                if (this.SUPPLIER_IDs != null)
                {
                    listVHisSupplyOrderExpression.Add(o => this.SUPPLIER_IDs.Contains(o.SUPPLIER_ID));
                }
                if (this.SUPPLY_ORDER_STT.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.SUPPLY_ORDER_STT == this.SUPPLY_ORDER_STT.Value);
                }
                if (this.SUPPLY_ORDER_STTs != null)
                {
                    listVHisSupplyOrderExpression.Add(o => this.SUPPLY_ORDER_STTs.Contains(o.SUPPLY_ORDER_STT));
                }
                if (this.MAIL_STTs != null)
                {
                    listVHisSupplyOrderExpression.Add(o => o.MAIL_STT.HasValue && this.MAIL_STTs.Contains(o.MAIL_STT.Value));
                }
                if (this.HAS_MAIL_STT.HasValue && this.HAS_MAIL_STT.Value)
                {
                    listVHisSupplyOrderExpression.Add(o => o.MAIL_STT.HasValue);
                }
                if (this.HAS_MAIL_STT.HasValue && !this.HAS_MAIL_STT.Value)
                {
                    listVHisSupplyOrderExpression.Add(o => !o.MAIL_STT.HasValue);
                }
                if (this.ORDER_TIME_FROM.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.ORDER_TIME.HasValue && o.ORDER_TIME.Value >= this.ORDER_TIME_FROM.Value);
                }
                if (this.ORDER_TIME_TO.HasValue)
                {
                    listVHisSupplyOrderExpression.Add(o => o.ORDER_TIME.HasValue && o.ORDER_TIME.Value <= this.ORDER_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.SUPPLY_ORDER_CODE__EXACT))
                {
                    listVHisSupplyOrderExpression.Add(o => o.SUPPLY_ORDER_CODE == this.SUPPLY_ORDER_CODE__EXACT);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisSupplyOrderExpression.Add(o =>
                        o.SUPPLY_ORDER_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.SUPPLIER_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.SUPPLIER_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.DESCRIPTION.ToLower().Contains(this.KEY_WORD) ||
                        o.ORDER_LOGINNAME.ToLower().Contains(this.KEY_WORD) ||
                        o.ORDER_USERNAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVHisSupplyOrderExpression.AddRange(listVHisSupplyOrderExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisSupplyOrderExpression.Clear();
                search.listVHisSupplyOrderExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
