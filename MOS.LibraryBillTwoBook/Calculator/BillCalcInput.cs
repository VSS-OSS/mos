using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    public class BillCalcInput
    {
        public HIS_SERE_SERV SereServ { get; set; }
        public HIS_SERE_SERV_BILL RecieptSSBill { get; set; } // null nếu không dùng
        public V_HIS_SERE_SERV_5 SereServ5 { get; set; }

        public long PatientTypeIdBhyt { get; set; }
        public long PatientTypeIdFee { get; set; }
        public long PatientTypeIdService { get; set; }
        public List<HIS_PATIENT_TYPE> LstPatientType { get; set; }

        /// <summary>
        /// Khoa MOS.HIS_TRANSACTION.BILL_TWO_BOOK.MEDICINE_MATERIAL_ALWAYS_RECIEPT.
        /// Bat = dong thuoc / vat tu luon vao so bien lai, moi doi tuong thanh toan.
        /// Mau (BLOOD_ID) va cac dich vu khac giu nguyen cach chia cua option dang dung.
        /// </summary>
        public bool IsMedicineMaterialAlwaysReciept { get; set; }

        /// <summary>
        /// Dong dang tinh la thuoc / vat tu KINH DOANH nha thuoc (loai thuoc / vat tu IS_BUSINESS = 1).
        /// Ben goi gan theo tung dong. Khi bat IsMedicineMaterialAlwaysReciept, hang kinh doanh
        /// luon vao so hoa don dich vu (moi doi tuong), khong keo sang so bien lai.
        /// </summary>
        public bool IsBusinessGoods { get; set; }
    }
}
