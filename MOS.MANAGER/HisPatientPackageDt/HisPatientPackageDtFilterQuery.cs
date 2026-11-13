using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    public class HisPatientPackageDtFilterQuery : HisPatientPackageDtFilter
    {
        public HisPatientPackageDtFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_PACKAGE_DT, bool>>> listHisPatientPackageDtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_PACKAGE_DT, bool>>>();

        

        internal HisPatientPackageDtSO Query()
        {
            HisPatientPackageDtSO search = new HisPatientPackageDtSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisPatientPackageDtExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisPatientPackageDtExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisPatientPackageDtExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisPatientPackageDtExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.PATIENT_PACKAGE_ID.HasValue)
                {
                    listHisPatientPackageDtExpression.Add(o => o.PATIENT_PACKAGE_ID == this.PATIENT_PACKAGE_ID.Value);
                }
                if (this.PATIENT_PACKAGE_IDs != null)
                {
                    listHisPatientPackageDtExpression.Add(o => this.PATIENT_PACKAGE_IDs.Contains(o.PATIENT_PACKAGE_ID));
                }
                
                search.listHisPatientPackageDtExpression.AddRange(listHisPatientPackageDtExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisPatientPackageDtExpression.Clear();
                search.listHisPatientPackageDtExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
