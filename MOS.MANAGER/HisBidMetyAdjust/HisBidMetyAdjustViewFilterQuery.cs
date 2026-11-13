using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    public class HisBidMetyAdjustViewFilterQuery : HisBidMetyAdjustViewFilter
    {
        public HisBidMetyAdjustViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_BID_METY_ADJUST, bool>>> listVHisBidMetyAdjustExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_BID_METY_ADJUST, bool>>>();

        

        internal HisBidMetyAdjustSO Query()
        {
            HisBidMetyAdjustSO search = new HisBidMetyAdjustSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisBidMetyAdjustExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.SUPPLIER_ID.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.SUPPLIER_ID == this.SUPPLIER_ID.Value);
                }
                if (this.BID_MEDICINE_TYPE_ID.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.BID_MEDICINE_TYPE_ID == this.BID_MEDICINE_TYPE_ID.Value);
                }
                if (this.TDL_BID_ID.HasValue)
                {
                    listVHisBidMetyAdjustExpression.Add(o => o.TDL_BID_ID == this.TDL_BID_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisBidMetyAdjustExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.DESCRIPTION.ToLower().Contains(this.KEY_WORD) ||
                        o.SUPPLIER_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.SUPPLIER_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVHisBidMetyAdjustExpression.AddRange(listVHisBidMetyAdjustExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisBidMetyAdjustExpression.Clear();
                search.listVHisBidMetyAdjustExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
