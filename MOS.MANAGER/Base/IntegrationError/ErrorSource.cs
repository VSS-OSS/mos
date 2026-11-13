namespace MOS.MANAGER.Base.IntegrationError
{
    /// <summary>
    /// Nguồn gây lỗi khi MOS gọi một hệ thống tích hợp (ngân hàng, BHXH, LIS, PACS, cổng dữ liệu y tế...).
    /// Cùng giá trị với Inventec.Common.IntegrationError.ErrorSource phía máy trạm (vCong 62522),
    /// riêng giá trị 3 ở máy chủ là "lỗi tại máy chủ HIS" thay cho "lỗi tại máy trạm".
    /// </summary>
    public enum ErrorSource
    {
        /// <summary>Không kết nối được: mất mạng, timeout, DNS, tường lửa, SSL/TLS, cổng đối tác gián đoạn (HTTP 502/503/504).</summary>
        Connection = 1,

        /// <summary>Hệ thống đối tác nhận yêu cầu nhưng trả lỗi (mã lỗi/mô tả của họ, HTTP 400/500, dữ liệu trả về sai định dạng).</summary>
        Partner = 2,

        /// <summary>Lỗi tài nguyên trên máy chủ HIS: chứng thư/khóa ký cài trên máy chủ, quyền ghi file, ổ đĩa.</summary>
        Server = 3,

        /// <summary>Thiết lập/cấu hình tại viện chưa đúng: địa chỉ, tài khoản, mật khẩu, mã đơn vị, khóa bí mật (HTTP 401/403/404).</summary>
        Config = 4,

        /// <summary>Dữ liệu nghiệp vụ chưa hợp lệ, người dùng tự kiểm tra được.</summary>
        Business = 5,

        /// <summary>Lỗi xử lý bên trong phần mềm HIS (null reference, ép kiểu, lệch phiên bản thư viện...).</summary>
        Software = 6
    }
}
