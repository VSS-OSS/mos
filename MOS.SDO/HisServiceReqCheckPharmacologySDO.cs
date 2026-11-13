using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceReqCheckPharmacologySDO
    {
        /// <summary>
        /// Ho so dieu tri can kiem tra
        /// </summary>
        public long? TreatmentId { get; set; }

        /// <summary>
        /// Danh sach loai thuoc trong don dang ke
        /// </summary>
        public List<long> MedicineTypeIdS { get; set; }
    }
}
