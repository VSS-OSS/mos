
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisServiceReqEstimateWaitingFilter
    {
        /// <summary>
        /// Danh sach ID y lenh kham can tinh thoi gian du kien den luot kham
        /// </summary>
        public List<long> SERVICE_REQ_IDs { get; set; }

        public HisServiceReqEstimateWaitingFilter()
            : base()
        {
        }
    }
}
