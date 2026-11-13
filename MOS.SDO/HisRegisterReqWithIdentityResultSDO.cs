using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Ket qua cua nghiep vu cap so thu tu tiep don co xac dinh nguoi benh (man Ki-ot)
    /// </summary>
    public class HisRegisterReqWithIdentityResultSDO
    {
        /// <summary>
        /// Ban ghi vua cap. Khi da du luot thi la ban ghi so da cap gan nhat trong ngay
        /// </summary>
        public V_HIS_REGISTER_REQ RegisterReq { get; set; }

        /// <summary>
        /// True = nguoi benh da lay du so luong cho phep trong ngay, khong cap so moi
        /// </summary>
        public bool IsLimitReached { get; set; }

        /// <summary>
        /// So luot da cap cho nguoi do trong ngay tren toan vien
        /// </summary>
        public long IssuedCount { get; set; }

        /// <summary>
        /// Gioi han dang ap dung (0 = khong gioi han)
        /// </summary>
        public long MaxPerDay { get; set; }

        /// <summary>
        /// Ten day cua so da cap truoc do, de man Ki-ot huong dan nguoi benh ve dung quay.
        /// Rong khi chua du luot
        /// </summary>
        public string PreviousGateName { get; set; }
    }
}
