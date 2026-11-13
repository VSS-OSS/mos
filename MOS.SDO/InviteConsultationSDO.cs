using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class InviteConsultationSDO
    {
        public List<HIS_SPECIALIST_EXAM> SpecialistExams {get;set;}
    }

    public class InviteConsultationResultSDO
    {
        public List<HIS_SPECIALIST_EXAM> SpecialistExams { get; set; }
        public HIS_TRACKING Tracking { get; set; }
    }
}
