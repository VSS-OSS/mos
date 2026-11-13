using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAntibioticNewReg
{
    public class HisAntibioticNewRegViewFilterQuery : HisAntibioticNewRegViewFilter
    {
        public HisAntibioticNewRegViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_ANTIBIOTIC_NEW_REG, bool>>> listVHisAntibioticNewRegExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ANTIBIOTIC_NEW_REG, bool>>>();

        

        internal HisAntibioticNewRegSO Query()
        {
            HisAntibioticNewRegSO search = new HisAntibioticNewRegSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisAntibioticNewRegExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.ANTIBIOTIC_REQUEST_ID.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.ANTIBIOTIC_REQUEST_ID == this.ANTIBIOTIC_REQUEST_ID.Value);
                }

                if (this.ANTIBIOTIC_REQUEST_IDs != null && this.ANTIBIOTIC_REQUEST_IDs.Count > 0)
                {
                    listVHisAntibioticNewRegExpression.Add(o => this.ANTIBIOTIC_REQUEST_IDs.Contains(o.ANTIBIOTIC_REQUEST_ID));
                }
                if (this.TREATMENT_ID.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null && this.TREATMENT_IDs.Count > 0)
                {
                    listVHisAntibioticNewRegExpression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID.Value));
                }
                if (this.START_DATE_FROM.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.START_DATE.HasValue && o.START_DATE.Value >= this.START_DATE_FROM.Value);
                }
                if (this.START_DATE_TO.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.START_DATE.HasValue && o.START_DATE.Value <= this.START_DATE_TO.Value);
                }
                if (this.END_DATE_FROM.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.END_DATE.HasValue && o.END_DATE.Value >= this.END_DATE_FROM.Value);
                }
                if (this.END_DATE_TO.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.END_DATE.HasValue && o.END_DATE.Value <= this.END_DATE_TO.Value);
                }
                if (this.IS_APPROVAL_REQUIRED.HasValue)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.IS_APPROVAL_REQUIRED.HasValue && o.IS_APPROVAL_REQUIRED.Value == this.IS_APPROVAL_REQUIRED.Value);
                }
                if (this.IS_ANTIBIOTIC_REQUEST_STT_REQ_APP.HasValue && this.IS_ANTIBIOTIC_REQUEST_STT_REQ_APP.Value)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.ANTIBIOTIC_REQUEST_STT.HasValue && (o.ANTIBIOTIC_REQUEST_STT.Value == IMSys.DbConfig.HIS_RS.HIS_ANTIBIOTIC_REQUEST_STT.REQUEST || o.ANTIBIOTIC_REQUEST_STT.Value == IMSys.DbConfig.HIS_RS.HIS_ANTIBIOTIC_REQUEST_STT.APPROVED));
                }
                if (this.IS_ANTIBIOTIC_REQUEST_STT_REQ_APP.HasValue && !this.IS_ANTIBIOTIC_REQUEST_STT_REQ_APP.Value)
                {
                    listVHisAntibioticNewRegExpression.Add(o => o.ANTIBIOTIC_REQUEST_STT.HasValue);
                }
                search.listVHisAntibioticNewRegExpression.AddRange(listVHisAntibioticNewRegExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisAntibioticNewRegExpression.Clear();
                search.listVHisAntibioticNewRegExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
