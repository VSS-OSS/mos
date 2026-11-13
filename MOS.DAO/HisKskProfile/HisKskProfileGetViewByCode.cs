using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskProfile
{
    partial class HisKskProfileGet : EntityBase
    {
        public V_HIS_KSK_PROFILE GetViewByCode(string code, HisKskProfileSO search)
        {
            V_HIS_KSK_PROFILE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_KSK_PROFILE.AsQueryable().Where(p => p.TDL_PATIENT_CODE == code);
                        if (search.listVHisKskProfileExpression != null && search.listVHisKskProfileExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisKskProfileExpression)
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
