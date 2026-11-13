using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogGet : EntityBase
    {
        public Dictionary<string, HIS_MIMS_INTERACTION_LOG> GetDicByCode(HisMimsInteractionLogSO search, CommonParam param)
        {
            Dictionary<string, HIS_MIMS_INTERACTION_LOG> dic = new Dictionary<string, HIS_MIMS_INTERACTION_LOG>();
            try
            {
                List<HIS_MIMS_INTERACTION_LOG> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.MIMS_INTERACTION_LOG_CODE))
                        {
                            dic.Add(item.MIMS_INTERACTION_LOG_CODE, item);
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
