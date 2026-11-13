using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupplyOrder
{
    partial class HisSupplyOrderGet : EntityBase
    {
        public V_HIS_SUPPLY_ORDER GetViewByCode(string code, HisSupplyOrderSO search)
        {
            V_HIS_SUPPLY_ORDER result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_SUPPLY_ORDER.AsQueryable().Where(p => p.SUPPLY_ORDER_CODE == code);
                        if (search.listVHisSupplyOrderExpression != null && search.listVHisSupplyOrderExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisSupplyOrderExpression)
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
