namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao ghi nhan yeu cau ho tro da chuyen tiep len cong ty (api/HisSupportRequest/Forward).
    /// Goi sau khi da tao thanh cong yeu cau ben he thong cua cong ty
    /// </summary>
    public class HisSupportRequestForwardSDO
    {
        /// <summary>
        /// ID yeu cau da chuyen tiep
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Ma yeu cau ben he thong cua cong ty, khong bat buoc: thuong de trong vi he thong cong ty khong tra ve ma,
        /// chi dien khi cong ty bo sung hoac quan tri tra duoc ma. Co nhap thi toi da 50 byte
        /// </summary>
        public string CrmRequestCode { get; set; }

        /// <summary>
        /// Ghi chu ly do chuyen tiep
        /// </summary>
        public string FinishNote { get; set; }
    }
}
