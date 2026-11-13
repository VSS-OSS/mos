using MOS.EFMODEL.DataModels;

namespace MOS.SDO
{
    /// <summary>
    /// Mot dong trao doi tren yeu cau ho tro (api/HisSupportRequestCmt/GetView)
    /// </summary>
    public class HisSupportRequestCmtViewSDO : HIS_SUPPORT_REQUEST_CMT
    {
        /// <summary>
        /// Dong do nguoi dang dang nhap viet va la dong nguoi dung (duoc phep sua/xoa)
        /// </summary>
        public bool IS_MINE { get; set; }
    }
}
