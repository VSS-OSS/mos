namespace MOS.SDO
{
    /// <summary>
    /// Phong xu ly du kien cua MOT dich vu. Ket qua cua api/HisServiceReq/GetSuggestRoom.
    /// </summary>
    public class SuggestRoomResultSDO
    {
        /// <summary>
        /// Dich vu tuong ung trong danh sach gui len
        /// </summary>
        public long ServiceId { get; set; }

        /// <summary>
        /// Phong xu ly du kien
        /// </summary>
        public long RoomId { get; set; }

        public string RoomCode { get; set; }

        public string RoomName { get; set; }

        /// <summary>
        /// Khoa cua phong du kien
        /// </summary>
        public long DepartmentId { get; set; }

        public SuggestRoomResultSDO()
        {
        }
    }
}
