using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultGet : EntityBase
    {
        public Dictionary<string, HIS_DISEASE_DETAIL_RESULT> GetDicByCode(HisDiseaseDetailResultSO search, CommonParam param)
        {
            Dictionary<string, HIS_DISEASE_DETAIL_RESULT> dic = new Dictionary<string, HIS_DISEASE_DETAIL_RESULT>();
            try
            {
                List<HIS_DISEASE_DETAIL_RESULT> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.DISEASE_DETAIL_RESULT_CODE))
                        {
                            dic.Add(item.DISEASE_DETAIL_RESULT_CODE, item);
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
