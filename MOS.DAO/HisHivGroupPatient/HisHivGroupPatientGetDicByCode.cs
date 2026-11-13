using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHivGroupPatient
{
    partial class HisHivGroupPatientGet : EntityBase
    {
        public Dictionary<string, HIS_HIV_GROUP_PATIENT> GetDicByCode(HisHivGroupPatientSO search, CommonParam param)
        {
            Dictionary<string, HIS_HIV_GROUP_PATIENT> dic = new Dictionary<string, HIS_HIV_GROUP_PATIENT>();
            try
            {
                List<HIS_HIV_GROUP_PATIENT> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.HIV_GROUP_PATIENT_CODE))
                        {
                            dic.Add(item.HIV_GROUP_PATIENT_CODE, item);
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
