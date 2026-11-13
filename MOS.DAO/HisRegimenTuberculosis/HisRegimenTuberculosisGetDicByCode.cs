using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisGet : EntityBase
    {
        public Dictionary<string, HIS_REGIMEN_TUBERCULOSIS> GetDicByCode(HisRegimenTuberculosisSO search, CommonParam param)
        {
            Dictionary<string, HIS_REGIMEN_TUBERCULOSIS> dic = new Dictionary<string, HIS_REGIMEN_TUBERCULOSIS>();
            try
            {
                List<HIS_REGIMEN_TUBERCULOSIS> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.REGIMEN_TUBERCULOSIS_CODE))
                        {
                            dic.Add(item.REGIMEN_TUBERCULOSIS_CODE, item);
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
