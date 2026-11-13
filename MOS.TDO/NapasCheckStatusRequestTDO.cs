using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class NapasCheckStatusRequestTDO
    {
        public string caseId { get; set; }
        public string creationDateTime { get; set; }
        public string id { get; set; }
        public string transDateTime { get; set; }
        public decimal? amount { get; set; }
        public string issueBank { get; set; }
        public string shortSourceAccount { get; set; }
        public string refId { get; set; }
        public string addedInfo { get; set; }
    }
}
