using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyGet : EntityBase
    {
        public Dictionary<string, HIS_ICD_SKIN_PATHOLOGY> GetDicByCode(HisIcdSkinPathologySO search, CommonParam param)
        {
            Dictionary<string, HIS_ICD_SKIN_PATHOLOGY> dic = new Dictionary<string, HIS_ICD_SKIN_PATHOLOGY>();
            try
            {
                List<HIS_ICD_SKIN_PATHOLOGY> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.ICD_SKIN_PATHOLOGY_CODE))
                        {
                            dic.Add(item.ICD_SKIN_PATHOLOGY_CODE, item);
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
