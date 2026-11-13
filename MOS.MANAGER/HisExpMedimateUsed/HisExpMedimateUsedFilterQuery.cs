using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    public class HisExpMedimateUsedFilterQuery : HisExpMedimateUsedFilter
    {
        public HisExpMedimateUsedFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_EXP_MEDIMATE_USED, bool>>> listHisExpMedimateUsedExpression = new List<System.Linq.Expressions.Expression<Func<HIS_EXP_MEDIMATE_USED, bool>>>();

        

        internal HisExpMedimateUsedSO Query()
        {
            HisExpMedimateUsedSO search = new HisExpMedimateUsedSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisExpMedimateUsedExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisExpMedimateUsedExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisExpMedimateUsedExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisExpMedimateUsedExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.EXP_MEST_MATERIAL_ID.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.EXP_MEST_MATERIAL_ID == this.EXP_MEST_MATERIAL_ID.Value);
                }
                if (this.EXP_MEST_MEDICINE_ID.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.EXP_MEST_MEDICINE_ID == this.EXP_MEST_MEDICINE_ID.Value);
                }
                if (this.EXP_MEST_MEDICINE_IDs != null)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.EXP_MEST_MEDICINE_ID.HasValue && this.EXP_MEST_MEDICINE_IDs.Contains(o.EXP_MEST_MEDICINE_ID.Value));
                }
                if (this.TDL_TREATMENT_ID.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.TDL_TREATMENT_ID == this.TDL_TREATMENT_ID.Value);
                }
                if (this.MEDICATION_SESSION.HasValue)
                {
                    listHisExpMedimateUsedExpression.Add(o => o.MEDICATION_SESSION == this.MEDICATION_SESSION.Value);
                }
                search.listHisExpMedimateUsedExpression.AddRange(listHisExpMedimateUsedExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisExpMedimateUsedExpression.Clear();
                search.listHisExpMedimateUsedExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
