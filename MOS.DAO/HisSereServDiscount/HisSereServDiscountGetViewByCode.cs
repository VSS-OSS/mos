using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereServDiscount
{
    partial class HisSereServDiscountGet : EntityBase
    {
        public V_HIS_SERE_SERV_DISCOUNT GetViewByCode(string code, HisSereServDiscountSO search)
        {
            V_HIS_SERE_SERV_DISCOUNT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_SERE_SERV_DISCOUNT.AsQueryable().Where(p => p.SERE_SERV_DISCOUNT_CODE == code);
                        if (search.listVHisSereServDiscountExpression != null && search.listVHisSereServDiscountExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisSereServDiscountExpression)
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
