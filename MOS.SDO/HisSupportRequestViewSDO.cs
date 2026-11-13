using MOS.EFMODEL.DataModels;

namespace MOS.SDO
{
    /// <summary>
    /// Mot dong danh sach yeu cau ho tro: du lieu V_HIS_SUPPORT_REQUEST kem ten trang thai
    /// </summary>
    public class HisSupportRequestViewSDO : V_HIS_SUPPORT_REQUEST
    {
        /// <summary>
        /// Ten hien thi cua trang thai SUPPORT_REQUEST_STT, may chu gan de giao dien khong phai gan cung
        /// </summary>
        public string SUPPORT_REQUEST_STT_NAME { get; set; }
    }
}
