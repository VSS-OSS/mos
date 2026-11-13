using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    public class HisEcdsDiseaseCaseViewFilterQuery : HisEcdsDiseaseCaseViewFilter
    {
        public HisEcdsDiseaseCaseViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_DISEASE_CASE, bool>>> listVHisEcdsDiseaseCaseExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_DISEASE_CASE, bool>>>();

        

        internal HisEcdsDiseaseCaseSO Query()
        {
            HisEcdsDiseaseCaseSO search = new HisEcdsDiseaseCaseSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (!String.IsNullOrEmpty(this.TREATMENT_CODE))
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE);
                }
                if (this.TREATMENT_CODES != null)
                {
                    listVHisEcdsDiseaseCaseExpression.Add(o => this.TREATMENT_CODES.Contains(o.TREATMENT_CODE));
                }

                search.listVHisEcdsDiseaseCaseExpression.AddRange(listVHisEcdsDiseaseCaseExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisEcdsDiseaseCaseExpression.Clear();
                search.listVHisEcdsDiseaseCaseExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
