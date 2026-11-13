using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    public class HisPatientPackageDtViewFilterQuery : HisPatientPackageDtViewFilter
    {
        public HisPatientPackageDtViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_PACKAGE_DT, bool>>> listVHisPatientPackageDtExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_PACKAGE_DT, bool>>>();

        

        internal HisPatientPackageDtSO Query()
        {
            HisPatientPackageDtSO search = new HisPatientPackageDtSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisPatientPackageDtExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisPatientPackageDtExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisPatientPackageDtExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisPatientPackageDtExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.PATIENT_PACKAGE_ID.HasValue)
                {
                    listVHisPatientPackageDtExpression.Add(o => o.PATIENT_PACKAGE_ID == this.PATIENT_PACKAGE_ID.Value);
                }
                if (this.PATIENT_PACKAGE_IDs != null)
                {
                    listVHisPatientPackageDtExpression.Add(o => this.PATIENT_PACKAGE_IDs.Contains(o.PATIENT_PACKAGE_ID));
                }
                
                search.listVHisPatientPackageDtExpression.AddRange(listVHisPatientPackageDtExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisPatientPackageDtExpression.Clear();
                search.listVHisPatientPackageDtExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
