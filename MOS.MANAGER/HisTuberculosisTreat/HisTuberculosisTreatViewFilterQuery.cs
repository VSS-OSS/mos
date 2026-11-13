using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    public class HisTuberculosisTreatViewFilterQuery : HisTuberculosisTreatViewFilter
    {
        public HisTuberculosisTreatViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_TUBERCULOSIS_TREAT, bool>>> listVHisTuberculosisTreatExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TUBERCULOSIS_TREAT, bool>>>();

        

        internal HisTuberculosisTreatSO Query()
        {
            HisTuberculosisTreatSO search = new HisTuberculosisTreatSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisTuberculosisTreatExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.TREATMENT_ID.HasValue)
                {
                    listVHisTuberculosisTreatExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisTuberculosisTreatExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_CLASSIFY_HIV.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_CLASSIFY_KT.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_CLASSIFY_LOCATION.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_CLASSIFY_TS.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_TREATMEN_RESULT.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_TREATMENT_TYPE.ToLower().Contains(this.KEY_WORD) ||
                        o.REGIMEN_TUBERCULOSIS_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.TUBERCULOSIS_CLASSIFY_VK.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVHisTuberculosisTreatExpression.AddRange(listVHisTuberculosisTreatExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisTuberculosisTreatExpression.Clear();
                search.listVHisTuberculosisTreatExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
