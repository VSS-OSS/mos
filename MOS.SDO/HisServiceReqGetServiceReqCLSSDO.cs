using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Doi tuong tra ve cua API lay danh sach dieu phoi Can lam sang (CLS).
    /// Duoc anh xa truc tiep tu ket qua thu tuc PRO_GET_SERVICE_REQ_CLS.
    /// </summary>
    public class HisServiceReqGetServiceReqCLSSDO
    {
        /// <summary>ID y lenh (HIS_SERVICE_REQ)</summary>
        public long ID { get; set; }
        /// <summary>Ma dieu tri (TDL_TREATMENT_CODE)</summary>
        public string TREATMENT_CODE { get; set; }
        /// <summary>Ma y lenh</summary>
        public string SERVICE_REQ_CODE { get; set; }
        /// <summary>Ngay y lenh</summary>
        public long? INTRUCTION_DATE { get; set; }
        /// <summary>Thoi gian y lenh (yyyyMMddHHmmss)</summary>
        public long? INTRUCTION_TIME { get; set; }
        /// <summary>Danh sach ten dich vu trong y lenh</summary>
        public string SERVICE_NAMES { get; set; }
        /// <summary>So giuong (neu co)</summary>
        public string BED_NAME { get; set; }
        /// <summary>Ten benh nhan</summary>
        public string PATIENT_NAME { get; set; }
        /// <summary>Ngay sinh</summary>
        public long? PATIENT_DOB { get; set; }
        /// <summary>Dia chi</summary>
        public string PATIENT_ADDRESS { get; set; }
        /// <summary>Trang thai tong hop CLS: 1 Chua thuc hien / 2 Dang thuc hien / 3 Du ket qua</summary>
        public long? SERVICE_REQ_STT_ID { get; set; }
        /// <summary>Huong giai quyet</summary>
        public string SOLUTION_DES { get; set; }
        /// <summary>Tai khoan nguoi xem / xu ly</summary>
        public string VIEW_LOGINNAME { get; set; }
        /// <summary>Gioi tinh</summary>
        public string PATIENT_GENDER_NAME { get; set; }
        /// <summary>Doi tuong (BHYT, Vien phi, Nuoc ngoai...)</summary>
        public string PATIENT_TYPE_NAME { get; set; }
        /// <summary>Trang thai chi so xet nghiem: 1 binh thuong / 2 chua vuot nguong / 3 vuot nguong (null = mau trang)</summary>
        public long? WARNING { get; set; }
    }
}
