using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu tra soat ho so benh an theo bac si chi dinh (viec 53180 - Cach 2).
    ///
    /// Dung dung cac model cua HisTreatmentForRecordCheckingSDO (Cach 1) de hai luong
    /// tra soat cung an mot bo model - client khong phai map qua lai giua hai dang.
    ///
    /// Khac biet: pham vi la NHIEU ho so, nen Treatment tro thanh Treatments (danh sach),
    /// va co them 3 bang _SUM vi HIS_INFUSION / HIS_MEDI_REACT / HIS_TRANSFUSION khong co
    /// cot TREATMENT_ID - phai qua _SUM moi biet ban ghi thuoc ho so nao.
    /// </summary>
    public class HisServiceReqForRecordCheckingSDO
    {
        /// <summary>
        /// Ho so cua toan bo y lenh tim duoc. Client tra ma ho so / ma BN / ten BN tu day
        /// theo TREATMENT_ID, vi 6 bang y lenh ngoai HIS_SERVICE_REQ khong co cot TDL_.
        /// </summary>
        public List<HIS_TREATMENT> Treatments { get; set; }

        public List<HIS_SERVICE_REQ> ServiceReqs { get; set; }
        public List<HIS_TRACKING> Trackings { get; set; }
        public List<HIS_CARE> Cares { get; set; }
        public List<HIS_MEDI_REACT> MediReacts { get; set; }
        public List<HIS_DEBATE> Debates { get; set; }
        public List<HIS_INFUSION> Infusions { get; set; }
        public List<HIS_TRANSFUSION> Transfusions { get; set; }

        /// <summary>Duong noi HIS_INFUSION.INFUSION_SUM_ID -> TREATMENT_ID.</summary>
        public List<HIS_INFUSION_SUM> InfusionSums { get; set; }

        /// <summary>Duong noi HIS_MEDI_REACT.MEDI_REACT_SUM_ID -> TREATMENT_ID.</summary>
        public List<HIS_MEDI_REACT_SUM> MediReactSums { get; set; }

        /// <summary>Duong noi HIS_TRANSFUSION.TRANSFUSION_SUM_ID -> TREATMENT_ID.</summary>
        public List<HIS_TRANSFUSION_SUM> TransfusionSums { get; set; }
    }
}
