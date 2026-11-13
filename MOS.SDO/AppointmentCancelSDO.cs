using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class AppointmentCancelSDO
    {
        public long Id { get; set; } //id của HIS_APPOINTMENT
        public string CancelReason { get; set; }
    }
}
