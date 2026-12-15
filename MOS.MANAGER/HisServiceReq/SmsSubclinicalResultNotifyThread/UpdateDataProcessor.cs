using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.SmsSubclinicalResultNotifyThread
{
    class UpdateDataProcessor
    {
        public bool Run(List<long> ids)
        {
            try
            {
                if (ids != null && ids.Count > 0)
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_SERVICE_REQ SET IS_INFORM_RESULT_BY_SMS = 1 WHERE (IS_INFORM_RESULT_BY_SMS IS NULL OR IS_INFORM_RESULT_BY_SMS <> 1) AND " + SqlBind.AddIn(ps, "ID", ids);
                    return DAOWorker.SqlDAO.Execute(sql, ps);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return false;
        }
    }
}
