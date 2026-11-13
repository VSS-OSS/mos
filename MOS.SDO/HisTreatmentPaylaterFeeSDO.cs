using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Tinh trang vien phi cua ho so, kem can cu xac dinh dien thu sau
    /// </summary>
    public class HisTreatmentPaylaterFeeSDO
    {
        /// <summary>
        /// Can cu xac dinh dien thu sau
        /// </summary>
        public enum PaylaterReason
        {
            /// <summary>
            /// Khong thuoc dien thu sau
            /// </summary>
            NONE = 0,
            /// <summary>
            /// Ho so duoc danh dau cap cuu
            /// </summary>
            EMERGENCY = 1,
            /// <summary>
            /// Ho so co y lenh duoc tich thu sau
            /// </summary>
            SERVICE_REQ = 2,
            /// <summary>
            /// Ho so duoc danh dau cho no vien phi
            /// </summary>
            OWE_TYPE = 3,
            /// <summary>
            /// Khong lay duoc du lieu tien de xac dinh
            /// </summary>
            UNDETERMINED = 4,
        }

        public long TREATMENT_ID { get; set; }

        public string TREATMENT_CODE { get; set; }

        /// <summary>
        /// Tong chi phi (V_HIS_TREATMENT_FEE.TOTAL_PRICE)
        /// </summary>
        public decimal? TOTAL_PRICE { get; set; }

        /// <summary>
        /// Phan bao hiem tra (V_HIS_TREATMENT_FEE.TOTAL_HEIN_PRICE)
        /// </summary>
        public decimal? TOTAL_HEIN_PRICE { get; set; }

        /// <summary>
        /// Tong tien benh nhan phai tra (V_HIS_TREATMENT_FEE.TOTAL_PATIENT_PRICE)
        /// </summary>
        public decimal? TOTAL_PATIENT_PRICE { get; set; }

        /// <summary>
        /// So tien da thu, bang TOTAL_PATIENT_PRICE tru UNPAID
        /// </summary>
        public decimal? OBTAINED { get; set; }

        /// <summary>
        /// So tien con no, lay theo ham tinh con no chuan
        /// </summary>
        public decimal? UNPAID { get; set; }

        /// <summary>
        /// Ho so co thuoc dien thu sau hay khong
        /// </summary>
        public bool IS_PAYLATER { get; set; }

        /// <summary>
        /// Can cu xac dinh dien thu sau
        /// </summary>
        public PaylaterReason REASON { get; set; }

        /// <summary>
        /// Khong lay duoc ban ghi tien cua ho so. Khi do khong duoc coi la het no.
        /// </summary>
        public bool IS_UNDETERMINED { get; set; }
    }
}
