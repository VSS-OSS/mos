using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsAllergyMapping
{
    public class HisMimsAllergyMappingViewFilterQuery : HisMimsAllergyMappingViewFilter
    {
        public HisMimsAllergyMappingViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_ALLERGY_MAPPING, bool>>> listVHisMimsAllergyMappingExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_MIMS_ALLERGY_MAPPING, bool>>>();

        

        internal HisMimsAllergyMappingSO Query()
        {
            HisMimsAllergyMappingSO search = new HisMimsAllergyMappingSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisMimsAllergyMappingExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                
                search.listVHisMimsAllergyMappingExpression.AddRange(listVHisMimsAllergyMappingExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisMimsAllergyMappingExpression.Clear();
                search.listVHisMimsAllergyMappingExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
