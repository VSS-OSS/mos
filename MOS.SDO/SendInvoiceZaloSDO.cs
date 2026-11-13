namespace MOS.SDO
{
    /// <summary>
    /// Input cho API SendInvoiceZalo: gửi Zalo thông báo hóa đơn điện tử cho bệnh nhân.
    /// </summary>
    public class SendInvoiceZaloSDO
    {
        /// <summary>Hồ sơ điều trị của giao dịch xuất hóa đơn.</summary>
        public long TreatmentId { get; set; }

        /// <summary>Mã giao dịch = mã tra cứu (ma_tra_cuu) gửi cho bệnh nhân.</summary>
        public string TransactionCode { get; set; }

        /// <summary>Mã mẫu ZNS. Bỏ trống => lấy từ cấu hình INVOICE_NOTIFY.</summary>
        public string TemplateId { get; set; }

        /// <summary>URL cổng tra cứu cho nút "Xem chi tiết" (Frontend đã resolve theo nhà cung cấp).</summary>
        public string LookupUrl { get; set; }

        /// <summary>SĐT nhận tin. Bỏ trống => Backend tự lấy từ hồ sơ điều trị (ưu tiên di động bệnh nhân).</summary>
        public string PhoneNumber { get; set; }
    }

    /// <summary>Kết quả gửi Zalo hóa đơn cho một giao dịch.</summary>
    public class SendInvoiceZaloResultSDO
    {
        public bool IsSuccess { get; set; }
        public string Phone { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
