using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionPayform
{
    partial class HisTransactionPayformGet : EntityBase
    {
        public Dictionary<string, HIS_TRANSACTION_PAYFORM> GetDicByCode(HisTransactionPayformSO search, CommonParam param)
        {
            Dictionary<string, HIS_TRANSACTION_PAYFORM> dic = new Dictionary<string, HIS_TRANSACTION_PAYFORM>();
            try
            {
                List<HIS_TRANSACTION_PAYFORM> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.TRANSACTION_PAYFORM_CODE))
                        {
                            dic.Add(item.TRANSACTION_PAYFORM_CODE, item);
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
