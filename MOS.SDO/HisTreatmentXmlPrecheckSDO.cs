using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao chuc nang luu ket qua kiem tra loi ho so XML (man hinh Xuat XML 130)
    /// Duoc goi nhieu lan trong mot luot chay: mot lan ghi nhan da gui, roi nhieu lan luu tang dan ket qua
    /// </summary>
    public class HisTreatmentUpdateXmlPrecheckResultSDO
    {
        /// <summary>
        /// Danh sach ket qua theo tung ho so. Toi da 200 phan tu mot luot goi
        /// </summary>
        public List<HisTreatmentXmlPrecheckResultADO> XmlPrecheckResults { get; set; }
    }

    /// <summary>
    /// Ket qua soat loi cua mot ho so dieu tri
    /// </summary>
    public class HisTreatmentXmlPrecheckResultADO
    {
        /// <summary>
        /// Ma dinh danh dot dieu tri can ghi nhan ket qua
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Ten tep XML da gui len he ngoai.
        /// Bat buoc khi trang thai tong the thuoc 1/2/3/4; duoc de trong khi trang thai la 5
        /// </summary>
        public string XmlPrecheckFileName { get; set; }

        /// <summary>
        /// Thoi diem gui, dinh dang yyyyMMddHHmmss.
        /// Chi dien o luot ghi nhan da gui — su co mat cua truong nay la dau hieu nhan biet mot luot gui moi
        /// </summary>
        public long? XmlPrecheckSendTime { get; set; }

        /// <summary>
        /// Thoi diem lay ket qua, dinh dang yyyyMMddHHmmss. De trong o luot ghi nhan da gui
        /// </summary>
        public long? XmlPrecheckTime { get; set; }

        /// <summary>
        /// Trang thai tong the — xem bang gia tri XmlPrecheckResultOption
        /// </summary>
        public short XmlPrecheckResult { get; set; }

        /// <summary>
        /// Tong so dong loi tra ve, do tram dem san
        /// </summary>
        public long? XmlPrecheckErrNum { get; set; }

        /// <summary>
        /// So dong loi muc nghiem trong, do tram dem san. Khong vuot tong so loi
        /// </summary>
        public long? XmlPrecheckCrtNum { get; set; }

        /// <summary>
        /// Chi tiet loi theo quy cach co cau truc (bay thanh phan moi dong),
        /// hoac ly do khong kiem tra duoc khi trang thai la 5.
        /// LUU Y: truong nay chua du lieu benh nhan — TUYET DOI khong ghi ra tep nhat ky (QT-28)
        /// </summary>
        public string XmlPrecheckDesc { get; set; }
    }

    /// <summary>
    /// Ket qua tra ve sau khi ghi nhan ket qua soat loi
    /// </summary>
    public class HisTreatmentXmlPrecheckSaveResultSDO
    {
        /// <summary>
        /// Toan bo danh sach da ghi nhan thanh cong hay chua
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Ly do khi ca luot goi bi tu choi (tinh nang chua kich hoat, vuot so phan tu cho phep...)
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Danh sach ho so ghi nhan that bai kem ly do, de man hinh bao lai cho nguoi dung
        /// </summary>
        public List<HisTreatmentXmlPrecheckFailADO> FailList { get; set; }
    }

    /// <summary>
    /// Mot ho so ghi nhan that bai
    /// </summary>
    public class HisTreatmentXmlPrecheckFailADO
    {
        public long TreatmentId { get; set; }

        /// <summary>
        /// Ly do dang nghiep vu — khong chua du lieu benh nhan
        /// </summary>
        public string Message { get; set; }
    }

    /// <summary>
    /// Du lieu dau vao chuc nang doc lai ket qua kiem tra da luu
    /// </summary>
    public class HisTreatmentGetXmlPrecheckDetailSDO
    {
        /// <summary>
        /// Danh sach ma dinh danh dot dieu tri can lay ket qua. Toi da 50 phan tu
        /// </summary>
        public List<long> TreatmentIds { get; set; }
    }

    /// <summary>
    /// Ket qua kiem tra da luu cua mot ho so dieu tri.
    /// LUU Y: chua du lieu benh nhan — khong ghi noi dung ra nhat ky o bat ky tang nao (QT-28)
    /// </summary>
    public class HisTreatmentXmlPrecheckDetailADO
    {
        public long TreatmentId { get; set; }
        public string XmlPrecheckFileName { get; set; }
        public long? XmlPrecheckSendTime { get; set; }
        public long? XmlPrecheckTime { get; set; }
        public short? XmlPrecheckResult { get; set; }
        public long? XmlPrecheckErrNum { get; set; }
        public long? XmlPrecheckCrtNum { get; set; }
        public string XmlPrecheckDesc { get; set; }
    }
}
