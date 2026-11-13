using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class PatientPackageUpdateSDO
    {
        public HIS_PATIENT_PACKAGE PatientPackage { get; set; }

        /// <summary>
        /// Danh sach chi tiet can sua
        /// </summary>
        public List<HIS_PATIENT_PACKAGE_DT> PatientPackageDtUpdates { get; set; }

        /// <summary>
        /// Danh sach chi tiet can xoa
        /// </summary>
        public List<HIS_PATIENT_PACKAGE_DT> PatientPackageDtDeletes { get; set; }

        /// <summary>
        /// Danh sach chi tiet them moi
        /// </summary>
        public List<HIS_PATIENT_PACKAGE_DT> PatientPackageDtCreates { get; set; }
    }
}
