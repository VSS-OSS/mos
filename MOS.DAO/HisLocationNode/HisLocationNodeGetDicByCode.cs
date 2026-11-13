using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisLocationNode
{
    partial class HisLocationNodeGet : EntityBase
    {
        public Dictionary<string, HIS_LOCATION_NODE> GetDicByCode(HisLocationNodeSO search, CommonParam param)
        {
            Dictionary<string, HIS_LOCATION_NODE> dic = new Dictionary<string, HIS_LOCATION_NODE>();
            try
            {
                List<HIS_LOCATION_NODE> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.LOCATION_NODE_CODE))
                        {
                            dic.Add(item.LOCATION_NODE_CODE, item);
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
