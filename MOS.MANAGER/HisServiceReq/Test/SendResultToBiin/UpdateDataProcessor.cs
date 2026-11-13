using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Test.SendResultToBiin
{
    class UpdateDataProcessor
    {
        public bool Run(List<HIS_SERVICE_REQ> serviceReq)
        {
            try
            {
                if (serviceReq != null && serviceReq.Count > 0)
                {
                    List<string> lstSql = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (var item in serviceReq)
                    {
                        lstSql.Add("UPDATE HIS_SERVICE_REQ SET BIIN_TEST_RESULT = :" + SqlBind.AddP(sqlParams, item.BIIN_TEST_RESULT)
                            + " WHERE ID = :" + SqlBind.AddP(sqlParams, item.ID));
                    }
                    return DAOWorker.SqlDAO.Execute(lstSql, sqlParams);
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
