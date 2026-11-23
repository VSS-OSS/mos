using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentOutPaper
{
    public class HisTreatmentOutPaperFilterQuery : HisTreatmentOutPaperFilter
    {
        public HisTreatmentOutPaperFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_OUT_PAPER, bool>>> listHisTreatmentOutPaperExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_OUT_PAPER, bool>>>();

        

        internal HisTreatmentOutPaperSO Query()
        {
            HisTreatmentOutPaperSO search = new HisTreatmentOutPaperSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisTreatmentOutPaperExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.TREATMENT_ID.HasValue)
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null)
                {
                    listHisTreatmentOutPaperExpression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID));
                }

                #region bo sung dieu kien loc mac dinh tranh cao tai he thong
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listHisTreatmentOutPaperExpression))
                {
                    listHisTreatmentOutPaperExpression.Add(o => o.ID == NEGATIVE_ID);
                }
                #endregion
                search.listHisTreatmentOutPaperExpression.AddRange(listHisTreatmentOutPaperExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisTreatmentOutPaperExpression.Clear();
                search.listHisTreatmentOutPaperExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
