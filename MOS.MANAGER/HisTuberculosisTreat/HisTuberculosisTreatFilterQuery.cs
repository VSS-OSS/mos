using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    public class HisTuberculosisTreatFilterQuery : HisTuberculosisTreatFilter
    {
        public HisTuberculosisTreatFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_TUBERCULOSIS_TREAT, bool>>> listHisTuberculosisTreatExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TUBERCULOSIS_TREAT, bool>>>();

        

        internal HisTuberculosisTreatSO Query()
        {
            HisTuberculosisTreatSO search = new HisTuberculosisTreatSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisTuberculosisTreatExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisTuberculosisTreatExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisTuberculosisTreatExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisTuberculosisTreatExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.TREATMENT_ID.HasValue)
                {
                    listHisTuberculosisTreatExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null && this.TREATMENT_IDs.Count > 0)
                {
                    listHisTuberculosisTreatExpression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID));
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisTuberculosisTreatExpression.Add(o =>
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

                search.listHisTuberculosisTreatExpression.AddRange(listHisTuberculosisTreatExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisTuberculosisTreatExpression.Clear();
                search.listHisTuberculosisTreatExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
