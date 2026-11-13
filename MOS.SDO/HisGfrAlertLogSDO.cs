using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisGfrAlertLogSDO
    {
        public long? MedicineTypeId { get; set; }
        public long? WarningTime { get; set; }
        public string WarningContent { get; set; }
        public string WarningType { get; set; }
        public decimal? Overdose { get; set; }
        public string DoctorDecides { get; set; }
        public string OverKidneyReason { get; set; }
        public string CreatininValue { get; set; }
        public string Egfr { get; set; }
        public string Clcr { get; set; }
        public string Uacr { get; set; }
        public string Upcr { get; set; }
        public long? IntructionTime { get; set; }
        public long? UseTime { get; set; }
    }

    public class CreateGfrAlertLogThreadData
    {
        public List<HisGfrAlertLogSDO> HisGfrAlertLogs { get; set; }
        public HIS_TREATMENT HisTreatment { get; set; }
        public List<HIS_SERVICE_REQ> HisServiceReqs { get; set; }
    }
}
