using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class NcdWhoStatusSDO
    {
        public long TreatmentId { get; set; }
        public short NcdWhoResult { get; set; }
        public string NcdWhoDescription { get; set; }
    }
}
