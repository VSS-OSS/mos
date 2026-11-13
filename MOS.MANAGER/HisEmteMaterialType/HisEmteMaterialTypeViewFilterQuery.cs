using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEmteMaterialType
{
    public class HisEmteMaterialTypeViewFilterQuery : HisEmteMaterialTypeViewFilter
    {
        public HisEmteMaterialTypeViewFilterQuery()
            : base()
        {

        }
        
        internal List<System.Linq.Expressions.Expression<Func<V_HIS_EMTE_MATERIAL_TYPE, bool>>> listVHisEmteMaterialTypeExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_EMTE_MATERIAL_TYPE, bool>>>();

        

        internal HisEmteMaterialTypeSO Query()
        {
            HisEmteMaterialTypeSO search = new HisEmteMaterialTypeSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.EXP_MEST_TEMPLATE_ID.HasValue)
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.EXP_MEST_TEMPLATE_ID == this.EXP_MEST_TEMPLATE_ID.Value);
                }

                #region bo sung dieu kien loc mac dinh tranh cao tai he thong
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listVHisEmteMaterialTypeExpression) && !ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(search.listVHisEmteMaterialTypeExpression))
                {
                    listVHisEmteMaterialTypeExpression.Add(o => o.ID == NEGATIVE_ID);
                }
                #endregion
                search.listVHisEmteMaterialTypeExpression.AddRange(listVHisEmteMaterialTypeExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisEmteMaterialTypeExpression.Clear();
                search.listVHisEmteMaterialTypeExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
