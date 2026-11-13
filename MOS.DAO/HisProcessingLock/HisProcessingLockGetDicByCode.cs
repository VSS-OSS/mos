using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisProcessingLock
{
    partial class HisProcessingLockGet : EntityBase
    {
        public Dictionary<string, HIS_PROCESSING_LOCK> GetDicByCode(HisProcessingLockSO search, CommonParam param)
        {
            Dictionary<string, HIS_PROCESSING_LOCK> dic = new Dictionary<string, HIS_PROCESSING_LOCK>();
            try
            {
                List<HIS_PROCESSING_LOCK> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.PROCESSING_LOCK_CODE))
                        {
                            dic.Add(item.PROCESSING_LOCK_CODE, item);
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
