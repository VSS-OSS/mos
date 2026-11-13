using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereNmse
{
    partial class HisSereNmseGet : EntityBase
    {
        public V_HIS_SERE_NMSE GetViewByCode(string code, HisSereNmseSO search)
        {
            V_HIS_SERE_NMSE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_SERE_NMSE.AsQueryable().Where(p => p.SERE_NMSE_CODE == code);
                        if (search.listVHisSereNmseExpression != null && search.listVHisSereNmseExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisSereNmseExpression)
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
