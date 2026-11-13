using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSurgQuota
{
    partial class HisSurgQuotaGet : EntityBase
    {
        public HIS_SURG_QUOTA GetByCode(string code, HisSurgQuotaSO search)
        {
            HIS_SURG_QUOTA result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_SURG_QUOTA.AsQueryable().Where(p => p.SURG_QUOTA_CODE == code);
                        if (search.listHisSurgQuotaExpression != null && search.listHisSurgQuotaExpression.Count > 0)
                        {
                            foreach (var item in search.listHisSurgQuotaExpression)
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
