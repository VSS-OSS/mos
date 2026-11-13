using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Ket qua tra cuu danh sach yeu cau ho tro (api/HisSupportRequest/GetView)
    /// </summary>
    public class HisSupportRequestViewResultSDO
    {
        /// <summary>
        /// Danh sach yeu cau theo dieu kien loc (trang hien tai neu co phan trang)
        /// </summary>
        public List<HisSupportRequestViewSDO> Data { get; set; }

        /// <summary>
        /// Tong so ban ghi thoa dieu kien (giong Param.Count khi co phan trang)
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Nguoi goi co quyen quan tri hay khong, giao dien dung de bat/tat cac nut thao tac
        /// </summary>
        public bool IsAdmin { get; set; }
    }
}
