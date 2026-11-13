using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisSupportRequestFileFilter : FilterBase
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
        /// Loai tep: 1 nguoi dung dinh kem, 2 anh chup man hinh, 3 nhat ky he thong
        /// </summary>
        public short? FILE_KIND { get; set; }

        public HisSupportRequestFileFilter()
            : base()
        {
        }
    }
}
