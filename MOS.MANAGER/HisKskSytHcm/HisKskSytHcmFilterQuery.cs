using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcm
{
    public class HisKskSytHcmFilterQuery : HisKskSytHcmFilter
    {
        public HisKskSytHcmFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYT_HCM, bool>>> listHisKskSytHcmExpression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYT_HCM, bool>>>();

        

        internal HisKskSytHcmSO Query()
        {
            HisKskSytHcmSO search = new HisKskSytHcmSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisKskSytHcmExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisKskSytHcmExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisKskSytHcmExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisKskSytHcmExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.KSK_OVER_EIGHTEEN_ID.HasValue)
                {
                    listHisKskSytHcmExpression.Add(o => o.KSK_OVER_EIGHTEEN_ID == this.KSK_OVER_EIGHTEEN_ID.Value);
                }
                if (this.KSK_OVER_EIGHTEEN_IDs != null)
                {
                    listHisKskSytHcmExpression.Add(o => this.KSK_OVER_EIGHTEEN_IDs.Contains(o.KSK_OVER_EIGHTEEN_ID));
                }

                search.listHisKskSytHcmExpression.AddRange(listHisKskSytHcmExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisKskSytHcmExpression.Clear();
                search.listHisKskSytHcmExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
