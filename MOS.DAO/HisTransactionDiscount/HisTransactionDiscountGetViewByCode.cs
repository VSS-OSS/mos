using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionDiscount
{
    partial class HisTransactionDiscountGet : EntityBase
    {
        public V_HIS_TRANSACTION_DISCOUNT GetViewByCode(string code, HisTransactionDiscountSO search)
        {
            V_HIS_TRANSACTION_DISCOUNT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_TRANSACTION_DISCOUNT.AsQueryable().Where(p => p.TRANSACTION_DISCOUNT_CODE == code);
                        if (search.listVHisTransactionDiscountExpression != null && search.listVHisTransactionDiscountExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisTransactionDiscountExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        result = query.SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
