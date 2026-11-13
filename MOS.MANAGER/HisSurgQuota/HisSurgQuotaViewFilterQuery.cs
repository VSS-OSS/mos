using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuota
{
    public class HisSurgQuotaViewFilterQuery : HisSurgQuotaViewFilter
    {
        public HisSurgQuotaViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_SURG_QUOTA, bool>>> listVHisSurgQuotaExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SURG_QUOTA, bool>>>();

        

        internal HisSurgQuotaSO Query()
        {
            HisSurgQuotaSO search = new HisSurgQuotaSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisSurgQuotaExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisSurgQuotaExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisSurgQuotaExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisSurgQuotaExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.SERVICE_TYPE_ID.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.SERVICE_TYPE_ID == this.SERVICE_TYPE_ID.Value);
                }
                if (this.SERVICE_TYPE_IDs != null && this.SERVICE_TYPE_IDs.Count > 0)
                {
                    listVHisSurgQuotaExpression.Add(o => this.SERVICE_TYPE_IDs.Contains(o.SERVICE_TYPE_ID));
                }
                if (this.PTTT_GROUP_ID.HasValue)
                {
                    listVHisSurgQuotaExpression.Add(o => o.PTTT_GROUP_ID == this.PTTT_GROUP_ID.Value);
                }
                if (this.PTTT_GROUP_IDs != null && this.PTTT_GROUP_IDs.Count > 0)
                {
                    listVHisSurgQuotaExpression.Add(o => this.PTTT_GROUP_IDs.Contains(o.PTTT_GROUP_ID));
                }
                if (!String.IsNullOrEmpty(this.SPECIALITY_KEY))
                {
                    listVHisSurgQuotaExpression.Add(o => o.SPECIALITY_KEY == this.SPECIALITY_KEY);
                }
                if (!String.IsNullOrEmpty(this.HEIN_SERVICE_BHYT_CODE))
                {
                    listVHisSurgQuotaExpression.Add(o => this.HEIN_SERVICE_BHYT_CODE.StartsWith(o.SPECIALITY_KEY));
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisSurgQuotaExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.SERVICE_TYPE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.PTTT_GROUP_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.SPECIALITY_KEY.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listVHisSurgQuotaExpression.AddRange(listVHisSurgQuotaExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisSurgQuotaExpression.Clear();
                search.listVHisSurgQuotaExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
