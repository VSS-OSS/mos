using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    public class ReportCommentGetPagingFilter
    {
        public string ServiceCode { get; set; }
        public string ParentId { get; set; } //Id của nhận xét cha
    }
}
