using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceExternalBloodSDO : HisServiceReqSDO
    {
        public long InstructionTime { get; set; }
        public long MediStockId { get; set; }
        public short? BloodLevel { get; set; }
        public List<BloodReqSDO> BloodReqs { get; set; }
    }

    public class BloodReqSDO
    {
        public long BLOOD_TYPE_ID { get; set; }
        public long BLOOD_ABO_ID { get; set; }
        public long BLOOD_RH_ID { get; set; }
        public long PATIENT_TYPE_ID { get; set; }
        public decimal AMOUNT { get; set; }
    }
}
