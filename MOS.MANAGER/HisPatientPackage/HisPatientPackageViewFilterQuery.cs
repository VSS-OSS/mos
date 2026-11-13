using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackage
{
    public class HisPatientPackageViewFilterQuery : HisPatientPackageViewFilter
    {
        public HisPatientPackageViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_PACKAGE, bool>>> listVHisPatientPackageExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_PACKAGE, bool>>>();

        

        internal HisPatientPackageSO Query()
        {
            HisPatientPackageSO search = new HisPatientPackageSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisPatientPackageExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisPatientPackageExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisPatientPackageExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisPatientPackageExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisPatientPackageExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisPatientPackageExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisPatientPackageExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisPatientPackageExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisPatientPackageExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisPatientPackageExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (!String.IsNullOrEmpty(this.PATIENT_CODE))
                {
                    listVHisPatientPackageExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE);
                }

                if (!String.IsNullOrEmpty(this.PATIENT_NAME))
                {
                    this.PATIENT_NAME = this.PATIENT_NAME.ToLower().Trim();
                    listVHisPatientPackageExpression.Add(o => o.PATIENT_NAME.ToLower().Contains(this.PATIENT_NAME));
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisPatientPackageExpression.Add(o =>
                        o.PACKAGE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_MOBILE.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_PHONE.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_CMND_NUMBER.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_CCCD_NUMBER.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_HEIN_CARD_NUMBER.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVHisPatientPackageExpression.AddRange(listVHisPatientPackageExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisPatientPackageExpression.Clear();
                search.listVHisPatientPackageExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
