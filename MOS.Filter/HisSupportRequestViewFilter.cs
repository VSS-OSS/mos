using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisSupportRequestViewFilter : FilterBase
    {
        /// <summary>
        /// Ma yeu cau (so khop chinh xac)
        /// </summary>
        public string SUPPORT_REQUEST_CODE__EXACT { get; set; }
        /// <summary>
        /// Trang thai: 1 Moi tao, 2 Dang xu ly, 3 Hoan thanh, 4 Tu choi, 5 Da chuyen cong ty
        /// </summary>
        public short? SUPPORT_REQUEST_STT { get; set; }
        /// <summary>
        /// Danh sach trang thai
        /// </summary>
        public List<short> SUPPORT_REQUEST_STTs { get; set; }
        /// <summary>
        /// Tai khoan nguoi tao
        /// </summary>
        public string REQUEST_LOGINNAME__EXACT { get; set; }
        /// <summary>
        /// Tai khoan nguoi tiep nhan
        /// </summary>
        public string RECEIVE_LOGINNAME__EXACT { get; set; }
        /// <summary>
        /// Tai khoan nguoi duoc chi dinh
        /// </summary>
        public string ASSIGNEE_LOGINNAME__EXACT { get; set; }
        /// <summary>
        /// Thoi diem tao tu (yyyyMMddHHmmss)
        /// </summary>
        public long? REQUEST_TIME_FROM { get; set; }
        /// <summary>
        /// Thoi diem tao den (yyyyMMddHHmmss)
        /// </summary>
        public long? REQUEST_TIME_TO { get; set; }
        /// <summary>
        /// Khoa cua nguoi tao
        /// </summary>
        public long? REQUEST_DEPARTMENT_ID { get; set; }
        /// <summary>
        /// Co so
        /// </summary>
        public long? BRANCH_ID { get; set; }

        public HisSupportRequestViewFilter()
            : base()
        {
        }
    }
}
