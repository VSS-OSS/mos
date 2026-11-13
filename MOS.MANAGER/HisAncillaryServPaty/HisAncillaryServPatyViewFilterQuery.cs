using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    public class HisAncillaryServPatyViewFilterQuery : HisAncillaryServPatyViewFilter
    {
        public HisAncillaryServPatyViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_ANCILLARY_SERV_PATY, bool>>> listVHisAncillaryServPatyExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ANCILLARY_SERV_PATY, bool>>>();

        

        internal HisAncillaryServPatySO Query()
        {
            HisAncillaryServPatySO search = new HisAncillaryServPatySO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisAncillaryServPatyExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.SERVICE_ID.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.SERVICE_ID == this.SERVICE_ID.Value);
                }
                if (this.PATIENT_TYPE_ID.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.PATIENT_TYPE_ID == this.PATIENT_TYPE_ID.Value);
                }
                if (this.CHILD_SERVICE_ID.HasValue)
                {
                    listVHisAncillaryServPatyExpression.Add(o => o.CHILD_SERVICE_ID.HasValue && o.CHILD_SERVICE_ID.Value == this.CHILD_SERVICE_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisAncillaryServPatyExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                         o.CHILD_SERVICE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.CHILD_SERVICE_NAME.ToLower().Contains(this.KEY_WORD) ||
                         o.PATIENT_TYPE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_TYPE_NAME.ToLower().Contains(this.KEY_WORD) ||
                         o.SERVICE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.SERVICE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.PREFIX_BHYT_CODE.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listVHisAncillaryServPatyExpression.AddRange(listVHisAncillaryServPatyExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisAncillaryServPatyExpression.Clear();
                search.listVHisAncillaryServPatyExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
