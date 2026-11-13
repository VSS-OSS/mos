using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPreparationsBlood
{
    partial class HisPreparationsBloodGet : EntityBase
    {
        public Dictionary<string, HIS_PREPARATIONS_BLOOD> GetDicByCode(HisPreparationsBloodSO search, CommonParam param)
        {
            Dictionary<string, HIS_PREPARATIONS_BLOOD> dic = new Dictionary<string, HIS_PREPARATIONS_BLOOD>();
            try
            {
                List<HIS_PREPARATIONS_BLOOD> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.PREPARATIONS_BLOOD_CODE))
                        {
                            dic.Add(item.PREPARATIONS_BLOOD_CODE, item);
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
