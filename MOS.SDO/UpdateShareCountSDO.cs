using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class UpdateShareCountSDO
    {
        public List<long> BedLogIds { get; set; }
        public long? ShareCount { get; set; }
    }
}
