using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    public class HisDrugUseAnalysisFilterQuery : HisDrugUseAnalysisFilter
    {
        public HisDrugUseAnalysisFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_DRUG_USE_ANALYSIS, bool>>> listHisDrugUseAnalysisExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DRUG_USE_ANALYSIS, bool>>>();

        

        internal HisDrugUseAnalysisSO Query()
        {
            HisDrugUseAnalysisSO search = new HisDrugUseAnalysisSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisDrugUseAnalysisExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.TRACKING_ID.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.TRACKING_ID.Value == this.TRACKING_ID.Value);
                }
                if (this.TDL_TREATMENT_ID.HasValue)
                {
                    listHisDrugUseAnalysisExpression.Add(o => o.TDL_TREATMENT_ID.Value == this.TDL_TREATMENT_ID.Value);
                }
                search.listHisDrugUseAnalysisExpression.AddRange(listHisDrugUseAnalysisExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisDrugUseAnalysisExpression.Clear();
                search.listHisDrugUseAnalysisExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
