using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHolidayPolicies
{
    partial class HisHolidayPoliciesGet : EntityBase
    {
        public HIS_HOLIDAY_POLICIES GetByCode(string code, HisHolidayPoliciesSO search)
        {
            HIS_HOLIDAY_POLICIES result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_HOLIDAY_POLICIES.AsQueryable().Where(p => p.HOLIDAY_POLICIES_CODE == code);
                        if (search.listHisHolidayPoliciesExpression != null && search.listHisHolidayPoliciesExpression.Count > 0)
                        {
                            foreach (var item in search.listHisHolidayPoliciesExpression)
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
