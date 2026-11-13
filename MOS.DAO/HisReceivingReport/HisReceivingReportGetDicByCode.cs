using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisReceivingReport
{
    partial class HisReceivingReportGet : EntityBase
    {
        public Dictionary<string, HIS_RECEIVING_REPORT> GetDicByCode(HisReceivingReportSO search, CommonParam param)
        {
            Dictionary<string, HIS_RECEIVING_REPORT> dic = new Dictionary<string, HIS_RECEIVING_REPORT>();
            try
            {
                List<HIS_RECEIVING_REPORT> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.RECEIVING_REPORT_CODE))
                        {
                            dic.Add(item.RECEIVING_REPORT_CODE, item);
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
