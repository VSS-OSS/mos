namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao chuyen yeu cau ho tro sang trang thai ket thuc (api/HisSupportRequest/Finish)
    /// </summary>
    public class HisSupportRequestFinishSDO
    {
        /// <summary>
        /// ID yeu cau can dong
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Trang thai dich: 3 = Hoan thanh, 4 = Tu choi
        /// </summary>
        public short SupportRequestStt { get; set; }

        /// <summary>
        /// Ghi chu ket qua hoac ly do tu choi (bat buoc khi tu choi)
        /// </summary>
        public string FinishNote { get; set; }
    }
}
