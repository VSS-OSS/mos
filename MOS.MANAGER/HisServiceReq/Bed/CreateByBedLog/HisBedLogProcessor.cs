using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Bed.CreateByBedLog
{
    class HisBedLogProcessor: BusinessBase
    {
        internal HisBedLogProcessor()
            : base()
        {
        }

        internal HisBedLogProcessor(CommonParam param)
            : base(param)
        {
        }

        internal void Run(Dictionary<long, List<HIS_SERVICE_REQ>> dicData)
        {
            if (dicData == null || dicData.Count <= 0)
            {
                return;
            }
            List<string> list = new List<string>();
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            foreach (KeyValuePair<long, List<HIS_SERVICE_REQ>> dicDatum in dicData)
            {
                List<long> elements = dicDatum.Value.Select((HIS_SERVICE_REQ s) => s.ID).ToList();
                string query = "UPDATE HIS_SERVICE_REQ SET BED_LOG_ID = :" + SqlBind.AddP(dictionary, dicDatum.Key) + " WHERE  %IN_CLAUSE%";
                query = DAOWorker.SqlDAO.AddInClause(elements, query, "ID");
                list.Add(query);
            }
            if (IsNotNullOrEmpty(list) && !DAOWorker.SqlDAO.Execute(list, dictionary))
            {
                throw new Exception("Cap nhat HIS_SERVICE_REQ that bai. rollback du lieu");
            }
        }
    }
}
