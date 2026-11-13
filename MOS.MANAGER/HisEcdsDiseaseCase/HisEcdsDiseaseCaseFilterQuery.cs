using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    public class HisEcdsDiseaseCaseFilterQuery : HisEcdsDiseaseCaseFilter
    {
        public HisEcdsDiseaseCaseFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_ECDS_DISEASE_CASE, bool>>> listHisEcdsDiseaseCaseExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ECDS_DISEASE_CASE, bool>>>();

        

        internal HisEcdsDiseaseCaseSO Query()
        {
            HisEcdsDiseaseCaseSO search = new HisEcdsDiseaseCaseSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisEcdsDiseaseCaseExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listHisEcdsDiseaseCaseExpression.AddRange(listHisEcdsDiseaseCaseExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisEcdsDiseaseCaseExpression.Clear();
                search.listHisEcdsDiseaseCaseExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
