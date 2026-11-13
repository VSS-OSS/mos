using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustGet : EntityBase
    {
        public Dictionary<string, HIS_BID_METY_ADJUST> GetDicByCode(HisBidMetyAdjustSO search, CommonParam param)
        {
            Dictionary<string, HIS_BID_METY_ADJUST> dic = new Dictionary<string, HIS_BID_METY_ADJUST>();
            try
            {
                List<HIS_BID_METY_ADJUST> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.BID_METY_ADJUST_CODE))
                        {
                            dic.Add(item.BID_METY_ADJUST_CODE, item);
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
