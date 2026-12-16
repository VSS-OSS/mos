using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs
{
    interface IPacsProcessor
    {
        /// <summary>
        /// sqls/sqlParams: ben goi tao chung, sau do Execute(sqls, sqlParams) (hoac truyen tiep vao UpdateStatus)
        /// </summary>
        bool SendOrder(PacsOrderData data, ref List<string> sqls, ref Dictionary<string, object> sqlParams);

        void UpdateStatus(List<PacsOrderData> listData, List<string> sqls, ref Dictionary<string, object> sqlParams);

        bool UpdatePatientInfo(HIS_PATIENT data, ref List<string> messages);
    }
}
