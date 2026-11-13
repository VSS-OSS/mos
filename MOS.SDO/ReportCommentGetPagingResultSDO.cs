using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class ReportCommentGetPagingResultSDO
    {
        public string Id { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public string Loginname { get; set; }
        public string Username { get; set; }
        public bool? IsAuthor { get; set; }
        public string Content { get; set; }
        public long? PostTime { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public long? NumOfReply { get; set; }
        public long? NumOfLiked { get; set; }
        public bool? IsYouLiked { get; set; }
    }
}
