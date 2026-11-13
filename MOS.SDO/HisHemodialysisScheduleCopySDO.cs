namespace MOS.SDO
{
    /// <summary>
    /// Input cho Sao chep lich chay than: copy toan bo slot (Phong, Ngay nguon) sang Ngay dich.
    /// </summary>
    public class HisHemodialysisScheduleCopySDO
    {
        public long RoomId { get; set; }
        /// <summary>Ngay nguon (yyyyMMddHHmmss, phan gio = 000000 theo convention HIS)</summary>
        public long SourceDate { get; set; }
        /// <summary>Ngay dich</summary>
        public long TargetDate { get; set; }
    }
}
