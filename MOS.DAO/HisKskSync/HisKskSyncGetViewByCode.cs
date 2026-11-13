using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSync
{
    partial class HisKskSyncGet : EntityBase
    {
        public V_HIS_KSK_SYNC GetViewByCode(string code, HisKskSyncSO search)
        {
            V_HIS_KSK_SYNC result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_KSK_SYNC.AsQueryable().Where(p => p.KSK_SYNC_CODE == code);
                        if (search.listVHisKskSyncExpression != null && search.listVHisKskSyncExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisKskSyncExpression)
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
