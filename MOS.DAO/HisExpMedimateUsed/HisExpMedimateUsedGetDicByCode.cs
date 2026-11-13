using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedGet : EntityBase
    {
        public Dictionary<string, HIS_EXP_MEDIMATE_USED> GetDicByCode(HisExpMedimateUsedSO search, CommonParam param)
        {
            Dictionary<string, HIS_EXP_MEDIMATE_USED> dic = new Dictionary<string, HIS_EXP_MEDIMATE_USED>();
            try
            {
                List<HIS_EXP_MEDIMATE_USED> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.EXP_MEDIMATE_USED_CODE))
                        {
                            dic.Add(item.EXP_MEDIMATE_USED_CODE, item);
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
