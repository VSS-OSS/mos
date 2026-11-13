using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiet
{
    public class HisDietFilterQuery : HisDietFilter
    {
        public HisDietFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_DIET, bool>>> listHisDietExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DIET, bool>>>();

        

        internal HisDietSO Query()
        {
            HisDietSO search = new HisDietSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisDietExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisDietExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisDietExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisDietExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisDietExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisDietExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisDietExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisDietExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisDietExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisDietExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                //Khong tra ve ban ghi da xoa mem (IS_DELETE = 1)
                listHisDietExpression.Add(o => !o.IS_DELETE.HasValue || o.IS_DELETE.Value != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE);

                if (!String.IsNullOrWhiteSpace(this.DIET_CODE__EXACT))
                {
                    listHisDietExpression.Add(o => o.DIET_CODE == this.DIET_CODE__EXACT);
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisDietExpression.Add(o => o.DIET_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.NUTRITION_INFO.ToLower().Contains(this.KEY_WORD)
                        || o.PROCESSING_FORM.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_APPLY.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listHisDietExpression.AddRange(listHisDietExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisDietExpression.Clear();
                search.listHisDietExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
