using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Tham so hoi truoc phong xu ly du kien cho cac dich vu dang duoc chon tren man hinh chi dinh.
    /// Chi DOC, khong tao y lenh. Xem SuggestRoomResultSDO.
    /// </summary>
    public class SuggestRoomSDO
    {
        /// <summary>
        /// Dot dieu tri dang chi dinh
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Phong chi dinh. De 0 thi lay theo phong lam viec cua token (giong luong chi dinh that).
        /// </summary>
        public long RequestRoomId { get; set; }

        /// <summary>
        /// Bat buoc lay dung RequestRoomId gui len, khong lay theo phong lam viec cua token.
        /// Giu cung y nghia voi AssignServiceSDO.ManualRequestRoomId de ket qua khop voi luc luu.
        /// </summary>
        public bool ManualRequestRoomId { get; set; }

        /// <summary>
        /// Cac thoi diem chi dinh. Trong luoc thi tu lay InstructionTime.
        /// </summary>
        public List<long> InstructionTimes { get; set; }

        /// <summary>
        /// Thoi diem chi dinh don le, dung khi InstructionTimes trong
        /// </summary>
        public long InstructionTime { get; set; }

        /// <summary>
        /// Danh sach dich vu dang duoc tick chon. Phai gui CA NHOM trong 1 lan goi:
        /// nghiep vu uu tien phong phu duoc nhieu dich vu nhat de gom benh nhan vao 1 phong,
        /// gui le tung dich vu se mat tac dung gom nhom.
        /// </summary>
        public List<ServiceReqDetailSDO> ServiceReqDetails { get; set; }

        public SuggestRoomSDO()
        {
        }
    }
}
