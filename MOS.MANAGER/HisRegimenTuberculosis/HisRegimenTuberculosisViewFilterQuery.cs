using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    public class HisRegimenTuberculosisViewFilterQuery : HisRegimenTuberculosisViewFilter
    {
        public HisRegimenTuberculosisViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_REGIMEN_TUBERCULOSIS, bool>>> listVHisRegimenTuberculosisExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_REGIMEN_TUBERCULOSIS, bool>>>();

        

        internal HisRegimenTuberculosisSO Query()
        {
            HisRegimenTuberculosisSO search = new HisRegimenTuberculosisSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisRegimenTuberculosisExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listVHisRegimenTuberculosisExpression.AddRange(listVHisRegimenTuberculosisExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisRegimenTuberculosisExpression.Clear();
                search.listVHisRegimenTuberculosisExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
