using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisInteractionReason
{
    partial class HisInteractionReasonGet : EntityBase
    {
        public V_HIS_INTERACTION_REASON GetViewByCode(string code, HisInteractionReasonSO search)
        {
            V_HIS_INTERACTION_REASON result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_INTERACTION_REASON.AsQueryable().Where(p => p.INTERACTION_REASON_CODE == code);
                        if (search.listVHisInteractionReasonExpression != null && search.listVHisInteractionReasonExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisInteractionReasonExpression)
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
