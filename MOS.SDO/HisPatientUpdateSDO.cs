using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisPatientUpdateSDO
    {
        public HIS_PATIENT HisPatient { get; set; }
        public bool UpdateTreatment { get; set; }
        public long? TreatmentId { get; set; }
        public byte[] ImgBhytData { get; set; }
        public byte[] ImgAvatarData { get; set; }
        public bool IsNotUpdateImage { get; set; }
        public bool IsUpdateEmr { get; set; }
        public bool IsUpdateVaccinationExam { get; set; }

        /// <summary>
        /// Co "man tinh" can ghi vao ho so dieu tri di kem (TreatmentId hoac ho so moi nhat khi UpdateTreatment).
        /// Chi xu ly khi bat cau hinh MOS.HIS_TREATMENT.FINISH.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION.
        /// true: man tinh; false: khong man tinh; null: khong doi co cua ho so.
        /// Chi ghi co, khong doi dien dieu tri (viec doi dien do buoc ket thuc dieu tri dam nhan).
        /// </summary>
        public bool? TreatmentIsChronic { get; set; }
    }
}
