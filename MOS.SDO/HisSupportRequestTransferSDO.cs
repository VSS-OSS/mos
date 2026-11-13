namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao chuyen viec yeu cau ho tro trong nhom quan tri (api/HisSupportRequest/Transfer)
    /// </summary>
    public class HisSupportRequestTransferSDO
    {
        /// <summary>
        /// ID yeu cau can chuyen
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Tai khoan nguoi nhan viec. Bat buoc khi yeu cau dang "Dang xu ly";
        /// khi yeu cau con "Moi tao" thi de trong nghia la tra viec ve danh sach chung
        /// </summary>
        public string TargetLoginname { get; set; }

        /// <summary>
        /// Ly do chuyen viec (bat buoc)
        /// </summary>
        public string Reason { get; set; }
    }
}
