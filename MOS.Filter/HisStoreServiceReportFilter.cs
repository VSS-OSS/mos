using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    public class HisStoreServiceReportFilter
    {
        public string Keyword { get; set; }
        public string ServiceCategoryCode { get; set; }
        public string OrderField { get; set; }
        public string OrderDirection { get; set; }
        public string FeeType { get; set; }

        public HisStoreServiceReportFilter()
            : base()
        {
        }
    }
}
