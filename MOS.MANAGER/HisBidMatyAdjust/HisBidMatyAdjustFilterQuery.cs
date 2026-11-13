using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    public class HisBidMatyAdjustFilterQuery : HisBidMatyAdjustFilter
    {
        public HisBidMatyAdjustFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_BID_MATY_ADJUST, bool>>> listHisBidMatyAdjustExpression = new List<System.Linq.Expressions.Expression<Func<HIS_BID_MATY_ADJUST, bool>>>();

        internal HisBidMatyAdjustSO Query()
        {
            HisBidMatyAdjustSO search = new HisBidMatyAdjustSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisBidMatyAdjustExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisBidMatyAdjustExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisBidMatyAdjustExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisBidMatyAdjustExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.SUPPLIER_ID.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.SUPPLIER_ID == this.SUPPLIER_ID.Value);
                }
                if (this.BID_MATERIAL_TYPE_ID.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.BID_MATERIAL_TYPE_ID == this.BID_MATERIAL_TYPE_ID.Value);
                }
                if (this.TDL_BID_ID.HasValue)
                {
                    listHisBidMatyAdjustExpression.Add(o => o.TDL_BID_ID == this.TDL_BID_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisBidMatyAdjustExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.DESCRIPTION.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listHisBidMatyAdjustExpression.AddRange(listHisBidMatyAdjustExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisBidMatyAdjustExpression.Clear();
                search.listHisBidMatyAdjustExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
