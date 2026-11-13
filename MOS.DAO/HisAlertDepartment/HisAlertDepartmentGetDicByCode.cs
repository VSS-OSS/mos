using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAlertDepartment
{
    partial class HisAlertDepartmentGet : EntityBase
    {
        public Dictionary<string, HIS_ALERT_DEPARTMENT> GetDicByCode(HisAlertDepartmentSO search, CommonParam param)
        {
            Dictionary<string, HIS_ALERT_DEPARTMENT> dic = new Dictionary<string, HIS_ALERT_DEPARTMENT>();
            try
            {
                List<HIS_ALERT_DEPARTMENT> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.ALERT_DEPARTMENT_CODE))
                        {
                            dic.Add(item.ALERT_DEPARTMENT_CODE, item);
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
