using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisStoreServiceReportBuySDO
    {
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public string SqlScript { get; set; }
        public string TemplateUrl { get; set; }
        public string Description { get; set; }
        public string Summary { get; set; }
        public decimal? Price { get; set; }
        public List<LicenseSDO> Licenses { get; set; }
    }

    public class LicenseSDO
    {
        public string SubCode { get; set; }
        public string AppCode { get; set; }
        public string LicenseCode { get; set; }
        public long? ExpiredTime { get; set; }
    }
}
