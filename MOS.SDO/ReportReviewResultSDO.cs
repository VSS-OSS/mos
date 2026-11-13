using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class ReportReviewResultSDO
    {
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public decimal? AverageRating { get; set; }
        public long? NumOfReview { get; set; }
        public long? NumOfRating1 { get; set; }
        public long? NumOfRating2 { get; set; }
        public long? NumOfRating3 { get; set; }
        public long? NumOfRating4 { get; set; }
        public long? NumOfRating5 { get; set; }
        public long? YourRating { get; set; }
    }
}
