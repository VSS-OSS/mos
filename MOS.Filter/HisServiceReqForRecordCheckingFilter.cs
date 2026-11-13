using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    /// <summary>
    /// Bo loc tra soat ho so benh an theo bac si chi dinh (viec 53180 - Cach 2).
    /// Khac HisTreatmentForRecordCheckingFilter (tra soat 1 ho so theo ma), bo loc nay
    /// quet nhieu ho so theo nguoi tao y lenh trong mot khoang thoi gian.
    ///
    /// Khong co DOCUMENT_TYPE_ID: API luon tra ve TOAN BO du lieu cua ca 7 nguon y lenh,
    /// giong hop dong cua GetInfoForRecordChecking. Client tu tach theo loai van ban
    /// dang chon o grid trai.
    /// </summary>
    public class HisServiceReqForRecordCheckingFilter : FilterBase
    {
        /// <summary>
        /// Tai khoan bac si chi dinh. Bat buoc.
        /// So sanh voi HIS_SERVICE_REQ.REQUEST_LOGINNAME va CREATOR cua 6 bang y lenh con lai.
        /// </summary>
        public string REQUEST_LOGINNAME { get; set; }

        /// <summary>
        /// Thoi gian tu, dang yyyyMMddHHmmss. Bat buoc.
        /// </summary>
        public long? FROM_TIME { get; set; }

        /// <summary>
        /// Thoi gian den, dang yyyyMMddHHmmss. Bat buoc.
        /// </summary>
        public long? TO_TIME { get; set; }

        /// <summary>
        /// true = chi lay ho so da ket thuc dieu tri; false = chi lay ho so chua ket thuc;
        /// null = khong loc theo trang thai ho so.
        /// </summary>
        public bool? IS_END_TREATMENT { get; set; }
    }
}
