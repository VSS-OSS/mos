using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseGet : EntityBase
    {
        public Dictionary<string, HIS_ECDS_DISEASE_CASE> GetDicByCode(HisEcdsDiseaseCaseSO search, CommonParam param)
        {
            Dictionary<string, HIS_ECDS_DISEASE_CASE> dic = new Dictionary<string, HIS_ECDS_DISEASE_CASE>();
            try
            {
                List<HIS_ECDS_DISEASE_CASE> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.ECDS_DISEASE_CASE_CODE))
                        {
                            dic.Add(item.ECDS_DISEASE_CASE_CODE, item);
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
