using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisStoreServiceReportDetailSDO
    {
        public long? ApprovedTime { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public string ServiceTypeCode { get; set; }
        public string ServiceTypeName { get; set; }
        public string ServiceCategoryCode { get; set; }
        public string ServiceCategoryName { get; set; }
        public string Status { get; set; }
        public string FeeType { get; set; }
        public decimal? Price { get; set; }
        public string AuthorLoginname { get; set; }
        public string AuthorFullName { get; set; }
        public string AuthorLogoUrl { get; set; }
        public string Description { get; set; }
        public string Summary { get; set; }
        public decimal? AverageRating { get; set; }
        public long? NumOfDownload { get; set; }
        public long? NumOfReview { get; set; }
        public long? NumOfComment { get; set; }
        public string ImageUrl { get; set; }
        public bool? IsInstalled { get; set; }
        public long? YourRating { get; set; }
        public List<string> ImageUrls { get; set; }
        public long? NumOfRating1 { get; set; }
        public long? NumOfRating2 { get; set; }
        public long? NumOfRating3 { get; set; }
        public long? NumOfRating4 { get; set; }
        public long? NumOfRating5 { get; set; }
        
        
    }
}
