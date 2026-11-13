namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao them/sua noi dung trao doi tren yeu cau ho tro
    /// (api/HisSupportRequestCmt/Create, api/HisSupportRequestCmt/Update)
    /// </summary>
    public class HisSupportRequestCmtSDO
    {
        /// <summary>
        /// ID noi dung trao doi can sua (chi dung cho Update)
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// ID yeu cau duoc trao doi (chi dung cho Create)
        /// </summary>
        public long SupportRequestId { get; set; }

        /// <summary>
        /// Noi dung trao doi (bat buoc)
        /// </summary>
        public string Content { get; set; }
    }
}
