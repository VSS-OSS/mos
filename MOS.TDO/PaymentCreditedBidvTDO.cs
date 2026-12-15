namespace MOS.TDO
{
    /// <summary>
    /// TKT-63. Thong bao "da ghi co" cua BIDV theo luong moi.
    /// Cau truc giu nguyen nhu PaymentBidvTDO (luong cu) va chi THEM creditDate, dung theo
    /// dac ta API_BIDV_ThongBaoGhiCo v0.1 muc 3.3 - de BIDV khong phai dung lai phan dong goi.
    ///
    /// Khong dung chung lop voi PaymentBidvTDO: hai dac ta co the doi doc lap, dung chung thi
    /// moi lan ngan hang doi mot ben lai phai kiem lai ben kia.
    /// </summary>
    public class PaymentCreditedBidvTDO
    {
        public string code { get; set; }
        public string message { get; set; }
        public string msgType { get; set; }
        public string txnId { get; set; }
        public string qrTrace { get; set; }
        public string bankCode { get; set; }
        public string mobile { get; set; }
        public string accountNo { get; set; }
        public string amount { get; set; }
        public string payDate { get; set; }
        public string merchantCode { get; set; }
        public string terminalId { get; set; }

        /// <summary>Thoi diem ngan hang ghi co cho benh vien. Truong duy nhat them so voi luong cu.</summary>
        public string creditDate { get; set; }

        public string checksum { get; set; }
    }
}
