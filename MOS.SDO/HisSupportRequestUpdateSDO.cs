namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao sua yeu cau ho tro (api/HisSupportRequest/Update).
    /// Chi nguoi tao duoc sua, khi yeu cau dang "Moi tao" va chua co nguoi tiep nhan
    /// </summary>
    public class HisSupportRequestUpdateSDO
    {
        /// <summary>
        /// ID yeu cau can sua
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Tieu de moi (bat buoc)
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Noi dung moi (bat buoc)
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Thong tin lien lac moi, de trong la xoa thong tin lien lac
        /// </summary>
        public string ContactInfo { get; set; }
    }
}
