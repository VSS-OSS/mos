using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatGet : EntityBase
    {
        public Dictionary<string, HIS_TUBERCULOSIS_TREAT> GetDicByCode(HisTuberculosisTreatSO search, CommonParam param)
        {
            Dictionary<string, HIS_TUBERCULOSIS_TREAT> dic = new Dictionary<string, HIS_TUBERCULOSIS_TREAT>();
            try
            {
                List<HIS_TUBERCULOSIS_TREAT> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.TUBERCULOSIS_TREAT_CODE))
                        {
                            dic.Add(item.TUBERCULOSIS_TREAT_CODE, item);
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
