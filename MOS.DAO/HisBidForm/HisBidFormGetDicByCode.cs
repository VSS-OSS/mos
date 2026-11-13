using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidForm
{
    partial class HisBidFormGet : EntityBase
    {
        public Dictionary<string, HIS_BID_FORM> GetDicByCode(HisBidFormSO search, CommonParam param)
        {
            Dictionary<string, HIS_BID_FORM> dic = new Dictionary<string, HIS_BID_FORM>();
            try
            {
                List<HIS_BID_FORM> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.BID_FORM_CODE))
                        {
                            dic.Add(item.BID_FORM_CODE, item);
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
