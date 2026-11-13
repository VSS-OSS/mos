using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    public class HisDepartmentExpeMatyFilterQuery : HisDepartmentExpeMatyFilter
    {
        public HisDepartmentExpeMatyFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_DEPARTMENT_EXPE_MATY, bool>>> listHisDepartmentExpeMatyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DEPARTMENT_EXPE_MATY, bool>>>();

        

        internal HisDepartmentExpeMatySO Query()
        {
            HisDepartmentExpeMatySO search = new HisDepartmentExpeMatySO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.DEPARTMENT_ID.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value);
                }
                if (this.MATERIAL_ID.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.MATERIAL_TYPE_ID == this.MATERIAL_ID.Value);
                }
                if (this.MEDI_STOCK_ID.HasValue)
                {
                    listHisDepartmentExpeMatyExpression.Add(o => o.MEDI_STOCK_ID == this.MEDI_STOCK_ID.Value);
                }
                search.listHisDepartmentExpeMatyExpression.AddRange(listHisDepartmentExpeMatyExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisDepartmentExpeMatyExpression.Clear();
                search.listHisDepartmentExpeMatyExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
