using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskUnderSix
{
    partial class HisKskUnderSixGet : EntityBase
    {
        public V_HIS_KSK_UNDER_SIX GetViewByCode(string code, HisKskUnderSixSO search)
        {
            V_HIS_KSK_UNDER_SIX result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_KSK_UNDER_SIX.AsQueryable().Where(p => p.KSK_UNDER_SIX_CODE == code);
                        if (search.listVHisKskUnderSixExpression != null && search.listVHisKskUnderSixExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisKskUnderSixExpression)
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
