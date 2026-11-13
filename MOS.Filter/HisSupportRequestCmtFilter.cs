using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisSupportRequestCmtFilter : FilterBase
    {
        /// <summary>
        /// Yeu cau ho tro
        /// </summary>
        public long? SUPPORT_REQUEST_ID { get; set; }
        /// <summary>
        /// Danh sach yeu cau ho tro
        /// </summary>
        public List<long> SUPPORT_REQUEST_IDs { get; set; }
        /// <summary>
        /// Phan loai: 1 nguoi dung viet, 2 dong he thong
        /// </summary>
        public short? CMT_TYPE { get; set; }
        /// <summary>
        /// Tai khoan nguoi viet
        /// </summary>
        public string CMT_LOGINNAME__EXACT { get; set; }

        public HisSupportRequestCmtFilter()
            : base()
        {
        }
    }
}
