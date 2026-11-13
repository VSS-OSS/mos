using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.CheckSereTimes
{
    public class HisSereServExtADO
    {
        public long ID { get; set; }
        public long? BEGIN_TIME { get; set; }
        public long? END_TIME { get; set; }
        public long? TDL_SERVICE_REQ_ID { get; set; }
        public long? TDL_TREATMENT_ID { get; set; }
        public long SERE_SERV_ID { get; set; }

        /// <summary>
        /// Loginname lam ban ghi nay bi coi la trung: EXECUTE_LOGINNAME cua y lenh (nhanh 1)
        /// hoac LOGINNAME cua thanh vien kip (nhanh 2 sau UNION).
        /// Nho cot nay phia C# moi nhom dung theo ca hai nhanh cua cau sql.
        /// </summary>
        public string MATCH_LOGINNAME { get; set; }

        //Lay luon trong cau sql de khong phai query lai HIS_SERE_SERV/HIS_SERVICE_REQ
        public long? SERVICE_REQ_ID { get; set; }
        public string SERVICE_REQ_CODE { get; set; }
        public string TDL_SERVICE_NAME { get; set; }
    }
}
