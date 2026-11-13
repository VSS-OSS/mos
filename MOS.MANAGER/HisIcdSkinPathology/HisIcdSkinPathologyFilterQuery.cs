using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    public class HisIcdSkinPathologyFilterQuery : HisIcdSkinPathologyFilter
    {
        public HisIcdSkinPathologyFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_ICD_SKIN_PATHOLOGY, bool>>> listHisIcdSkinPathologyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ICD_SKIN_PATHOLOGY, bool>>>();

        

        internal HisIcdSkinPathologySO Query()
        {
            HisIcdSkinPathologySO search = new HisIcdSkinPathologySO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisIcdSkinPathologyExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisIcdSkinPathologyExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisIcdSkinPathologyExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.ICD_SKIN_PATHOLOGY_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.ICD_SKIN_PATHOLOGY_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listHisIcdSkinPathologyExpression.AddRange(listHisIcdSkinPathologyExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisIcdSkinPathologyExpression.Clear();
                search.listHisIcdSkinPathologyExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
