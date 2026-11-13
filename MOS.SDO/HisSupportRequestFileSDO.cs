namespace MOS.SDO
{
    /// <summary>
    /// Tep dinh kem gui kem yeu cau ho tro (tep da duoc tai len kho tep cua benh vien truoc khi goi api)
    /// </summary>
    public class HisSupportRequestFileSDO
    {
        /// <summary>
        /// Ten tep hien thi. De trong thi lay theo ten tep trong duong dan
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Duong dan tep tren kho tep cua benh vien (bat buoc)
        /// </summary>
        public string FileUrl { get; set; }

        /// <summary>
        /// Dung luong tep, don vi byte (toi da 20 MB)
        /// </summary>
        public long? FileSize { get; set; }

        /// <summary>
        /// Loai tep: 1 = nguoi dung dinh kem (mac dinh), 2 = anh chup man hinh, 3 = nhat ky he thong
        /// </summary>
        public short? FileKind { get; set; }
    }
}
