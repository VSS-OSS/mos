using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.SDO
{
    /// <summary>
    /// Ra soat/bu cac yeu cau thanh toan QR ma ngan hang da bao thanh toan nhung HIS chua ghi nhan giao dich.
    /// </summary>
    public class HisTransReqBankRecoverSDO
    {
        /// <summary>
        /// Chi xu ly cac yeu cau nay. Rong thi quet theo khoang thoi gian tao yeu cau.
        /// </summary>
        public List<long> TransReqIds { get; set; }

        /// <summary>
        /// Thoi gian tao yeu cau tu (yyyyMMddHHmmss). Khong truyen: 3 ngay gan nhat.
        /// </summary>
        public long? CreateTimeFrom { get; set; }

        /// <summary>
        /// Thoi gian tao yeu cau den (yyyyMMddHHmmss). Khong truyen: hien tai.
        /// </summary>
        public long? CreateTimeTo { get; set; }

        /// <summary>
        /// true: chi liet ke, khong ghi nhan giao dich.
        /// </summary>
        public bool IsCheckOnly { get; set; }
    }

    public class HisTransReqBankRecoverResultSDO
    {
        public long TRANS_REQ_ID { get; set; }
        public string TRANS_REQ_CODE { get; set; }
        public short? TRANS_REQ_TYPE { get; set; }
        public decimal AMOUNT { get; set; }
        public string BANK { get; set; }
        public string BANK_TRANS_CODE { get; set; }
        public long? CREATE_TIME { get; set; }
        public string TDL_TREATMENT_CODE { get; set; }
        public string TDL_PATIENT_CODE { get; set; }
        public string TDL_PATIENT_NAME { get; set; }
        public string REQUEST_LOGINNAME { get; set; }

        /// <summary>
        /// Trang thai yeu cau truoc khi xu ly.
        /// </summary>
        public long? TRANS_REQ_STT_ID_BEFORE { get; set; }

        /// <summary>
        /// Trang thai yeu cau sau khi xu ly (bang truoc neu chi liet ke hoac khong xu ly).
        /// </summary>
        public long? TRANS_REQ_STT_ID { get; set; }

        /// <summary>
        /// Ly do loi gan nhat khi nhan thong bao thanh toan tu ngan hang.
        /// </summary>
        public string BANK_MESSAGE { get; set; }

        /// <summary>
        /// Da luu thong bao thanh toan co chu ky cua ngan hang (bu tu dong duoc).
        /// </summary>
        public bool HAS_BANK_DATA { get; set; }

        /// <summary>
        /// Lan xu ly nay da ghi nhan duoc giao dich.
        /// </summary>
        public bool IS_RECOVERED { get; set; }
        public string TRANSACTION_CODE { get; set; }

        /// <summary>
        /// Ket qua/huong xu ly.
        /// </summary>
        public string RECOVER_MESSAGE { get; set; }
    }
}
