using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisExpMediMateUsedSDO
    {
        public long ExpMediMateUsedId { get; set; }
        public long? ExpMestMedicineId { get; set; }
        public long? ExpMestMaterialId { get; set; }
        public long? TreatmentId { get; set; }
        public long? UseTime { get; set; }
        public decimal? Amount { get; set; }
        public long? MedicationSession { get; set; }
    }
}
