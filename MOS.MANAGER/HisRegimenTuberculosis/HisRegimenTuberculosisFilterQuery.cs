using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    public class HisRegimenTuberculosisFilterQuery : HisRegimenTuberculosisFilter
    {
        public HisRegimenTuberculosisFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TUBERCULOSIS, bool>>> listHisRegimenTuberculosisExpression = new List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TUBERCULOSIS, bool>>>();

        

        internal HisRegimenTuberculosisSO Query()
        {
            HisRegimenTuberculosisSO search = new HisRegimenTuberculosisSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisRegimenTuberculosisExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisRegimenTuberculosisExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisRegimenTuberculosisExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.REGIMEN_TUBERCULOSIS_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.REGIMEN_TUBERCULOSIS_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listHisRegimenTuberculosisExpression.AddRange(listHisRegimenTuberculosisExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisRegimenTuberculosisExpression.Clear();
                search.listHisRegimenTuberculosisExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
