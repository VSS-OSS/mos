using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisTransactionCancelSDO
    {
        public long TransactionId { get; set; }
        public long RequestRoomId { get; set; }
        public string CancelReason { get; set; }
        public long? CancelReasonId { get; set; }
        public long CancelTime { get; set; }
        public bool IsInternal { get; set; }
        /// <summary>
        /// Danh sach ID giao dich huy kem (cung lan thanh toan hai so voi TransactionId)
        /// </summary>
        public List<long> RelatedTransactionIds { get; set; }
    }
}
