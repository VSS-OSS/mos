using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Thoi gian du kien den luot kham (phut) = ESTIMATE_DURATION x WAITING_NUM
    /// </summary>
    public class HisServiceReqEstimateWaitingSDO
    {
        public long SERVICE_REQ_ID { get; set; }
        public long EXECUTE_ROOM_ID { get; set; }
        public Nullable<long> NUM_ORDER { get; set; }

        /// <summary>
        /// So y lenh kham chua xu ly dung truoc benh nhan
        /// </summary>
        public long WAITING_NUM { get; set; }

        /// <summary>
        /// Thoi gian du kien cua dich vu kham (phut) - HIS_SERVICE.ESTIMATE_DURATION
        /// </summary>
        public Nullable<decimal> ESTIMATE_DURATION { get; set; }

        /// <summary>
        /// So phut cho du kien da tinh san.
        /// Null khi WAITING_NUM = 0 (den luot ngay) hoac dich vu chua cau hinh thoi gian du kien
        /// </summary>
        public Nullable<long> ESTIMATE_WAITING_MINUTE { get; set; }
    }
}
