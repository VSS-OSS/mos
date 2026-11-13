using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustGet : EntityBase
    {
        public V_HIS_BID_MATY_ADJUST GetViewByCode(string code, HisBidMatyAdjustSO search)
        {
            V_HIS_BID_MATY_ADJUST result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_BID_MATY_ADJUST.AsQueryable().Where(p => p.BID_MATY_ADJUST_CODE == code);
                        if (search.listVHisBidMatyAdjustExpression != null && search.listVHisBidMatyAdjustExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisBidMatyAdjustExpression)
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
