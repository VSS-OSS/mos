using System.Collections.Generic;

namespace MOS.SDO
{
    public class TakeBedsHeldSDO
    {
        public List<long> BedIds { get; set; }

        public List<long> TreatmentIds { get; set; }
    }
}
