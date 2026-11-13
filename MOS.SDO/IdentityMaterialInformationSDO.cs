using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class IdentityMaterialInformationSDO
    {
        public string SerialNumber { get; set; }
        public long ImpMestMaterialId { get; set; }
        public string MaterialSize { get; set; }
        public string SerialNumberSeedCode { get; set; }
        public long SerialNumberGenSequence { get; set; }
    }
}
