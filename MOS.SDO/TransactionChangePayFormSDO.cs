using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TransactionChangePayFormSDO
    {
        public List<long> TransactionIds { get; set; }
        public long PayFormId { get; set; }
        public bool IsNeedUnlock { get; set; }
        public long? RequestRoomId { get; set; }
    }
}
