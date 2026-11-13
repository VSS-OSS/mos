using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class PatientPackageCreateSDO
    {
        public HIS_PATIENT_PACKAGE PatientPackage { get; set; }
        public List<HIS_PATIENT_PACKAGE_DT> PatientPackageDts { get; set; }
    }
}
