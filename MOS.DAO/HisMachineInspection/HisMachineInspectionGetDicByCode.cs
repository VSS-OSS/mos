using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMachineInspection
{
    partial class HisMachineInspectionGet : EntityBase
    {
        public Dictionary<string, HIS_MACHINE_INSPECTION> GetDicByCode(HisMachineInspectionSO search, CommonParam param)
        {
            Dictionary<string, HIS_MACHINE_INSPECTION> dic = new Dictionary<string, HIS_MACHINE_INSPECTION>();
            try
            {
                List<HIS_MACHINE_INSPECTION> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.MACHINE_INSPECTION_CODE))
                        {
                            dic.Add(item.MACHINE_INSPECTION_CODE, item);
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
