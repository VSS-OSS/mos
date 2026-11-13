using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisAppointmentRegisterSDO
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public long GenderId { get; set; }
        public long Dob { get; set; }
        public long AppointmentTime { get; set; }
        public string FullAddress { get; set; }
        public string Symptom { get; set; }
    }
}
