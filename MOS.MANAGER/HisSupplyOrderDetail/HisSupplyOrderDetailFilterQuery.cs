using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    public class HisSupplyOrderDetailFilterQuery : HisSupplyOrderDetailFilter
    {
        public HisSupplyOrderDetailFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_SUPPLY_ORDER_DETAIL, bool>>> listHisSupplyOrderDetailExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SUPPLY_ORDER_DETAIL, bool>>>();

        

        internal HisSupplyOrderDetailSO Query()
        {
            HisSupplyOrderDetailSO search = new HisSupplyOrderDetailSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisSupplyOrderDetailExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.SUPPLY_ORDER_ID.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.SUPPLY_ORDER_ID == this.SUPPLY_ORDER_ID.Value);
                }
                if (this.SUPPLY_ORDER_IDs != null)
                {
                    listHisSupplyOrderDetailExpression.Add(o => this.SUPPLY_ORDER_IDs.Contains(o.SUPPLY_ORDER_ID));
                }
                if (this.MEDICINE_TYPE_ID.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MEDICINE_TYPE_ID.HasValue && o.MEDICINE_TYPE_ID.Value == this.MEDICINE_TYPE_ID.Value);
                }
                if (this.MEDICINE_TYPE_IDs != null)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MEDICINE_TYPE_ID.HasValue && this.MEDICINE_TYPE_IDs.Contains(o.MEDICINE_TYPE_ID.Value));
                }
                if (this.MATERIAL_TYPE_ID.HasValue)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MATERIAL_TYPE_ID.HasValue && o.MATERIAL_TYPE_ID.Value == this.MATERIAL_TYPE_ID.Value);
                }
                if (this.MATERIAL_TYPE_IDs != null)
                {
                    listHisSupplyOrderDetailExpression.Add(o => o.MATERIAL_TYPE_ID.HasValue && this.MATERIAL_TYPE_IDs.Contains(o.MATERIAL_TYPE_ID.Value));
                }

                search.listHisSupplyOrderDetailExpression.AddRange(listHisSupplyOrderDetailExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisSupplyOrderDetailExpression.Clear();
                search.listHisSupplyOrderDetailExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
