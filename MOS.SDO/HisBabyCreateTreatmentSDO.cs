using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// TK-751: input of api/HisBaby/CreateTreatment - create the inpatient treatment of a newborn from HIS_BABY
    /// </summary>
    public class HisBabyCreateTreatmentSDO
    {
        /// <summary>
        /// HIS_BABY.ID
        /// </summary>
        public long BabyId { get; set; }

        /// <summary>
        /// Room the user is working in
        /// </summary>
        public long RequestRoomId { get; set; }

        /// <summary>
        /// In-code of the new treatment. Only sent when the hospital enters it manually (MOS.HIS_TREATMENT.IS_MANUAL_IN_CODE = 1),
        /// otherwise leave empty and MOS generates it
        /// </summary>
        public string InCode { get; set; }
    }

    /// <summary>
    /// TK-751: output of api/HisBaby/CreateTreatment
    /// </summary>
    public class HisBabyCreateTreatmentResultSDO
    {
        /// <summary>
        /// Baby after linking (BABY_TREATMENT_ID = HisTreatment.ID)
        /// </summary>
        public HIS_BABY HisBaby { get; set; }

        /// <summary>
        /// Patient created for the baby
        /// </summary>
        public HIS_PATIENT HisPatient { get; set; }

        /// <summary>
        /// Inpatient treatment created for the baby (TREATMENT_CODE, IN_CODE)
        /// </summary>
        public HIS_TREATMENT HisTreatment { get; set; }

        /// <summary>
        /// Patient type of the baby treatment
        /// </summary>
        public HIS_PATIENT_TYPE_ALTER HisPatientTypeAlter { get; set; }

        /// <summary>
        /// Bed room the baby was put in (the room the mother is in, no bed). Null when the mother is not in any bed room
        /// </summary>
        public HIS_TREATMENT_BED_ROOM HisTreatmentBedRoom { get; set; }
    }
}
