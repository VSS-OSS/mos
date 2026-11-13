using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDepaPatientType
{
    partial class HisDepaPatientTypeGet : EntityBase
    {
        public Dictionary<string, HIS_DEPA_PATIENT_TYPE> GetDicByCode(HisDepaPatientTypeSO search, CommonParam param)
        {
            Dictionary<string, HIS_DEPA_PATIENT_TYPE> dic = new Dictionary<string, HIS_DEPA_PATIENT_TYPE>();
            try
            {
                List<HIS_DEPA_PATIENT_TYPE> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.DEPA_PATIENT_TYPE_CODE))
                        {
                            dic.Add(item.DEPA_PATIENT_TYPE_CODE, item);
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
