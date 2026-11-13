using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsPatientProfile
{
    public class HisMimsPatientProfileFilterQuery : HisMimsPatientProfileFilter
    {
        public HisMimsPatientProfileFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_MIMS_PATIENT_PROFILE, bool>>> listHisMimsPatientProfileExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MIMS_PATIENT_PROFILE, bool>>>();

        internal HisMimsPatientProfileSO Query()
        {
            HisMimsPatientProfileSO search = new HisMimsPatientProfileSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisMimsPatientProfileExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisMimsPatientProfileExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisMimsPatientProfileExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisMimsPatientProfileExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.PATIENT_ID.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.PATIENT_ID == this.PATIENT_ID.Value);
                }
                if (this.PATIENT_IDs != null)
                {
                    listHisMimsPatientProfileExpression.Add(o => this.PATIENT_IDs.Contains(o.PATIENT_ID));
                }
                if (this.TREATMENT_ID.HasValue)
                {
                    listHisMimsPatientProfileExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }

                search.listHisMimsPatientProfileExpression.AddRange(listHisMimsPatientProfileExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisMimsPatientProfileExpression.Clear();
                search.listHisMimsPatientProfileExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
