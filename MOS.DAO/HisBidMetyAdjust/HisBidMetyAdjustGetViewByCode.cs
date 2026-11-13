using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustGet : EntityBase
    {
        public V_HIS_BID_METY_ADJUST GetViewByCode(string code, HisBidMetyAdjustSO search)
        {
            V_HIS_BID_METY_ADJUST result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_BID_METY_ADJUST.AsQueryable().Where(p => p.BID_METY_ADJUST_CODE == code);
                        if (search.listVHisBidMetyAdjustExpression != null && search.listVHisBidMetyAdjustExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisBidMetyAdjustExpression)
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
