using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class UpdateDoctorInfoSDO
    {
        public long TreatmentId { get; set; }
        public string DoctorLoginname { get; set; }
        public string DoctorUsername { get; set; }
    }
}
