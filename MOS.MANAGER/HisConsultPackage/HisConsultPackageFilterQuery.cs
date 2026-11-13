using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultPackage
{
    public class HisConsultPackageFilterQuery : HisConsultPackageFilter
    {
        public HisConsultPackageFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_CONSULT_PACKAGE, bool>>> listHisConsultPackageExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CONSULT_PACKAGE, bool>>>();

        

        internal HisConsultPackageSO Query()
        {
            HisConsultPackageSO search = new HisConsultPackageSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisConsultPackageExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisConsultPackageExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisConsultPackageExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisConsultPackageExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion


                if (this.SERVICE_CONSULT_ID.HasValue)
                {
                    listHisConsultPackageExpression.Add(o => o.SERVICE_CONSULT_ID == this.SERVICE_CONSULT_ID.Value);
                }
                
                search.listHisConsultPackageExpression.AddRange(listHisConsultPackageExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisConsultPackageExpression.Clear();
                search.listHisConsultPackageExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
