using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao tao yeu cau ho tro gui bo phan quan tri benh vien (api/HisSupportRequest/Create).
    /// Tai khoan, ten hien thi, thoi diem tao do may chu tu xac dinh tu phien dang nhap
    /// </summary>
    public class HisSupportRequestSDO
    {
        /// <summary>
        /// Tieu de yeu cau (bat buoc)
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Noi dung mo ta van de (bat buoc)
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Thong tin lien lac
        /// </summary>
        public string ContactInfo { get; set; }

        /// <summary>
        /// Ma dieu khien tu xa cua may tram
        /// </summary>
        public string AnydeskId { get; set; }

        /// <summary>
        /// Man hinh dang mo khi tao yeu cau
        /// </summary>
        public string ModuleLink { get; set; }

        /// <summary>
        /// Khoa cua nguoi tao
        /// </summary>
        public long? RequestDepartmentId { get; set; }

        /// <summary>
        /// Phong lam viec cua nguoi tao
        /// </summary>
        public long? RequestRoomId { get; set; }

        /// <summary>
        /// Co so noi phat sinh yeu cau
        /// </summary>
        public long? BranchId { get; set; }

        /// <summary>
        /// Tai khoan nguoi duoc chi dinh tiep nhan, de trong neu khong chon ai.
        /// Phai la nhan vien dang hoat dong co tich "Quan tri"
        /// </summary>
        public string AssigneeLoginname { get; set; }

        /// <summary>
        /// Danh sach tep dinh kem da tai len kho tep cua benh vien
        /// </summary>
        public List<HisSupportRequestFileSDO> Files { get; set; }
    }
}
