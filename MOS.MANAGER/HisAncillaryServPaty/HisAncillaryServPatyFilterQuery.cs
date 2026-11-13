using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    public class HisAncillaryServPatyFilterQuery : HisAncillaryServPatyFilter
    {
        public HisAncillaryServPatyFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_ANCILLARY_SERV_PATY, bool>>> listHisAncillaryServPatyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ANCILLARY_SERV_PATY, bool>>>();

        internal HisAncillaryServPatySO Query()
        {
            HisAncillaryServPatySO search = new HisAncillaryServPatySO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisAncillaryServPatyExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisAncillaryServPatyExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisAncillaryServPatyExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisAncillaryServPatyExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.SERVICE_ID.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.SERVICE_ID == this.SERVICE_ID.Value);
                }
                if (this.PATIENT_TYPE_ID.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.PATIENT_TYPE_ID == this.PATIENT_TYPE_ID.Value);
                }
                if (this.CHILD_SERVICE_ID.HasValue)
                {
                    listHisAncillaryServPatyExpression.Add(o => o.CHILD_SERVICE_ID.HasValue && o.CHILD_SERVICE_ID.Value == this.CHILD_SERVICE_ID.Value);
                }
                if (this.SERVICE_IDs != null && this.SERVICE_IDs.Count > 0)
                {
                    listHisAncillaryServPatyExpression.Add(o => this.SERVICE_IDs.Contains(o.SERVICE_ID));
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisAncillaryServPatyExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.PREFIX_BHYT_CODE.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listHisAncillaryServPatyExpression.AddRange(listHisAncillaryServPatyExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisAncillaryServPatyExpression.Clear();
                search.listHisAncillaryServPatyExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
