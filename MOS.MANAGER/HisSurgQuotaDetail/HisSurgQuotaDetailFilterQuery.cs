using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuotaDetail
{
    public class HisSurgQuotaDetailFilterQuery : HisSurgQuotaDetailFilter
    {
        public HisSurgQuotaDetailFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_SURG_QUOTA_DETAIL, bool>>> listHisSurgQuotaDetailExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SURG_QUOTA_DETAIL, bool>>>();

        

        internal HisSurgQuotaDetailSO Query()
        {
            HisSurgQuotaDetailSO search = new HisSurgQuotaDetailSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisSurgQuotaDetailExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.EXECUTE_ROLE_ID.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.EXECUTE_ROLE_ID == this.EXECUTE_ROLE_ID.Value);
                }
                if (this.SURG_QUOTA_IDs != null && this.SURG_QUOTA_IDs.Count > 0)
                {
                    listHisSurgQuotaDetailExpression.Add(o => this.SURG_QUOTA_IDs.Contains(o.SURG_QUOTA_ID));
                }
                if (this.SURG_QUOTA_ID.HasValue)
                {
                    listHisSurgQuotaDetailExpression.Add(o => o.SURG_QUOTA_ID == this.SURG_QUOTA_ID.Value);
                }
                if (this.SURG_QUOTA_IDs != null && this.SURG_QUOTA_IDs.Count > 0)
                {
                    listHisSurgQuotaDetailExpression.Add(o => this.SURG_QUOTA_IDs.Contains(o.SURG_QUOTA_ID));
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisSurgQuotaDetailExpression.Add(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listHisSurgQuotaDetailExpression.AddRange(listHisSurgQuotaDetailExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisSurgQuotaDetailExpression.Clear();
                search.listHisSurgQuotaDetailExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
