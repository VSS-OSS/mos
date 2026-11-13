using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPreparationsBlood
{
    partial class HisPreparationsBloodGet : EntityBase
    {
        public V_HIS_PREPARATIONS_BLOOD GetViewByCode(string code, HisPreparationsBloodSO search)
        {
            V_HIS_PREPARATIONS_BLOOD result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_PREPARATIONS_BLOOD.AsQueryable().Where(p => p.PREPARATIONS_BLOOD_CODE == code);
                        if (search.listVHisPreparationsBloodExpression != null && search.listVHisPreparationsBloodExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisPreparationsBloodExpression)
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
