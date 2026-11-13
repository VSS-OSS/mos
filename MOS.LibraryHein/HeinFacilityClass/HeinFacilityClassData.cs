using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryHein.Bhyt.HeinFacilityClass
{
    public class HeinFacilityClassData
    {
        public string HeinFacilityClassName { get; set; }
        public string HeinFacilityClassCode { get; set; }

        public HeinFacilityClassData()
        {
        }

        public HeinFacilityClassData(string heinFacilityClassName, string heinFacilityClassCode)
        {
            HeinFacilityClassName = heinFacilityClassName;
            HeinFacilityClassCode = heinFacilityClassCode;
        }
    }
}
