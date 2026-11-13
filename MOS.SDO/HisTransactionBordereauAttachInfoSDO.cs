using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Doi tuong cap nhat trang thai dinh kem bang ke (bordereau) len VNPT cho giao dich
    /// </summary>
    public class HisTransactionBordereauAttachInfoSDO
    {
        //Danh sach ID giao dich can cap nhat trang thai dinh kem
        public List<long> Ids { get; set; }
        //1 = Da dinh kem (Chua dinh kem duoc bieu dien bang STATUS = null - khong can API ghi)
        public short BordereauAttachStatus { get; set; }
    }
}
