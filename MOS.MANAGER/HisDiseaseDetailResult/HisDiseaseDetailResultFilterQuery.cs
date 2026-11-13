using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    public class HisDiseaseDetailResultFilterQuery : HisDiseaseDetailResultFilter
    {
        public HisDiseaseDetailResultFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_DISEASE_DETAIL_RESULT, bool>>> listHisDiseaseDetailResultExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DISEASE_DETAIL_RESULT, bool>>>();

        

        internal HisDiseaseDetailResultSO Query()
        {
            HisDiseaseDetailResultSO search = new HisDiseaseDetailResultSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisDiseaseDetailResultExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.KSK_GENERAL_ID.HasValue)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.KSK_GENERAL_ID == this.KSK_GENERAL_ID.Value);
                }
                if (this.KSK_GENERAL_IDs != null)
                {
                    listHisDiseaseDetailResultExpression.Add(o => o.KSK_GENERAL_ID.HasValue && this.KSK_GENERAL_IDs.Contains(o.KSK_GENERAL_ID.Value));
                }
                
                search.listHisDiseaseDetailResultExpression.AddRange(listHisDiseaseDetailResultExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisDiseaseDetailResultExpression.Clear();
                search.listHisDiseaseDetailResultExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
