using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    public class HisDrugUseAnalysisViewFilterQuery : HisDrugUseAnalysisViewFilter
    {
        public HisDrugUseAnalysisViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_DRUG_USE_ANALYSIS, bool>>> listVHisDrugUseAnalysisExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DRUG_USE_ANALYSIS, bool>>>();

        

        internal HisDrugUseAnalysisSO Query()
        {
            HisDrugUseAnalysisSO search = new HisDrugUseAnalysisSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisDrugUseAnalysisExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listVHisDrugUseAnalysisExpression.AddRange(listVHisDrugUseAnalysisExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisDrugUseAnalysisExpression.Clear();
                search.listVHisDrugUseAnalysisExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
