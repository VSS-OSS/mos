using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    public class HisKskSytHcmM2FilterQuery : HisKskSytHcmM2Filter
    {
        public HisKskSytHcmM2FilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYT_HCM_M2, bool>>> listHisKskSytHcmM2Expression = new List<System.Linq.Expressions.Expression<Func<HIS_KSK_SYT_HCM_M2, bool>>>();

        

        internal HisKskSytHcmM2SO Query()
        {
            HisKskSytHcmM2SO search = new HisKskSytHcmM2SO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisKskSytHcmM2Expression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisKskSytHcmM2Expression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisKskSytHcmM2Expression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisKskSytHcmM2Expression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.KSK_UNDER_EIGHTEEN_ID.HasValue)
                {
                    listHisKskSytHcmM2Expression.Add(o => o.KSK_UNDER_EIGHTEEN_ID == this.KSK_UNDER_EIGHTEEN_ID.Value);
                }
                if (this.KSK_UNDER_EIGHTEEN_IDs != null)
                {
                    listHisKskSytHcmM2Expression.Add(o => this.KSK_UNDER_EIGHTEEN_IDs.Contains(o.KSK_UNDER_EIGHTEEN_ID));
                }

                search.listHisKskSytHcmM2Expression.AddRange(listHisKskSytHcmM2Expression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisKskSytHcmM2Expression.Clear();
                search.listHisKskSytHcmM2Expression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
