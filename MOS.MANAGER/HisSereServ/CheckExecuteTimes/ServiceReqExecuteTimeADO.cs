using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServ.CheckExecuteTimes
{
    /// <summary>
    /// Chi lay cac cot can dung cua HIS_SERVICE_REQ, tranh SELECT * tren bang nhieu cot
    /// </summary>
    public class ServiceReqExecuteTimeADO
    {
        public long ID { get; set; }
        public string SERVICE_REQ_CODE { get; set; }
        public long SERVICE_REQ_TYPE_ID { get; set; }
        public string EXECUTE_LOGINNAME { get; set; }
        public string REQUEST_LOGINNAME { get; set; }
        public long? START_TIME { get; set; }
        public long INTRUCTION_TIME { get; set; }
    }
}
