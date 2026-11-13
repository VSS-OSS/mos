using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    public class HisDiseaseDetailResultViewFilterQuery : HisDiseaseDetailResultViewFilter
    {
        public HisDiseaseDetailResultViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_DISEASE_DETAIL_RESULT, bool>>> listVHisDiseaseDetailResultExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DISEASE_DETAIL_RESULT, bool>>>();

        

        internal HisDiseaseDetailResultSO Query()
        {
            HisDiseaseDetailResultSO search = new HisDiseaseDetailResultSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisDiseaseDetailResultExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listVHisDiseaseDetailResultExpression.AddRange(listVHisDiseaseDetailResultExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisDiseaseDetailResultExpression.Clear();
                search.listVHisDiseaseDetailResultExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
