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
        public Dictionary<string, HIS_HOLIDAY_POLICIES> GetDicByCode(HisHolidayPoliciesSO search, CommonParam param)
        {
            Dictionary<string, HIS_HOLIDAY_POLICIES> dic = new Dictionary<string, HIS_HOLIDAY_POLICIES>();
            try
            {
                List<HIS_HOLIDAY_POLICIES> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.HOLIDAY_POLICIES_CODE))
                        {
                            dic.Add(item.HOLIDAY_POLICIES_CODE, item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param), LogType.Error);
                LogSystem.Error(ex);
                dic.Clear();
            }
            return dic;
        }
    }
}
