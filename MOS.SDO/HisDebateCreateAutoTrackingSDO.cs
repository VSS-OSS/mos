using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.EFMODEL.DataModels;

namespace MOS.SDO
{
    public class HisDebateCreateAutoTrackingSDO
    {
        public HIS_DEBATE HisDebate { get; set; }
        public short? IsAutoCreateTracking { get; set; }
        public string MedicalInstruction { get; set; }
    }
}
