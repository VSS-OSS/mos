using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Dong thuoc tren phieu du tru cung ung (api/HisAnticipate/SupplySave)
    /// </summary>
    public class HisAnticipateSupplyMetySDO
    {
        public long MedicineTypeId { get; set; }
        /// <summary>
        /// So luong xin theo don vi tinh
        /// </summary>
        public decimal? Amount { get; set; }
        /// <summary>
        /// Nha cung cap du kien (in tach nhom)
        /// </summary>
        public long? SupplierId { get; set; }
        public string Note { get; set; }
    }

    /// <summary>
    /// Dong vat tu (gom hoa chat) tren phieu du tru cung ung (api/HisAnticipate/SupplySave)
    /// </summary>
    public class HisAnticipateSupplyMatySDO
    {
        public long MaterialTypeId { get; set; }
        public decimal? Amount { get; set; }
        public long? SupplierId { get; set; }
        public string Note { get; set; }
    }

    /// <summary>
    /// Luu nhap phieu du tru cung ung (api/HisAnticipate/SupplySave). Khong co Id: tao phieu moi o trang thai Nhap
    /// </summary>
    public class HisAnticipateSupplySaveSDO
    {
        public long? Id { get; set; }
        /// <summary>
        /// MODIFY_TIME da doc cua phieu (bat buoc khi co Id)
        /// </summary>
        public long? ModifyTime { get; set; }
        /// <summary>
        /// Kho chan lap du tru (luu vao RECEIVE_MEDI_STOCK_ID)
        /// </summary>
        public long MediStockId { get; set; }
        /// <summary>
        /// Ky du tru = ngay 01 cua thang, yyyyMM01000000
        /// </summary>
        public long SupplyPeriod { get; set; }
        public string Description { get; set; }
        /// <summary>
        /// Phong lam viec cua nguoi lap
        /// </summary>
        public long RequestRoomId { get; set; }
        public List<HisAnticipateSupplyMetySDO> Medicines { get; set; }
        public List<HisAnticipateSupplyMatySDO> Materials { get; set; }
    }

    /// <summary>
    /// Thao tac doi trang thai phieu du tru cung ung: gui duyet, Duoc xac nhan
    /// </summary>
    public class HisAnticipateSupplyActionSDO
    {
        public long Id { get; set; }
        /// <summary>
        /// MODIFY_TIME da doc cua phieu
        /// </summary>
        public long ModifyTime { get; set; }
    }

    /// <summary>
    /// So luong duyet cua 1 dong phieu du tru cung ung
    /// </summary>
    public class HisAnticipateSupplyApproveLineSDO
    {
        /// <summary>
        /// true: dong vat tu (HIS_ANTICIPATE_MATY), false: dong thuoc (HIS_ANTICIPATE_METY)
        /// </summary>
        public bool IsMaterial { get; set; }
        /// <summary>
        /// Id dong (HIS_ANTICIPATE_METY.ID hoac HIS_ANTICIPATE_MATY.ID)
        /// </summary>
        public long Id { get; set; }
        public decimal? ApprovalAmount { get; set; }
    }

    /// <summary>
    /// Ke toan duyet phieu du tru cung ung (api/HisAnticipate/SupplyApprove)
    /// </summary>
    public class HisAnticipateSupplyApproveSDO
    {
        public long Id { get; set; }
        public long ModifyTime { get; set; }
        /// <summary>
        /// Phai du moi dong cua phieu
        /// </summary>
        public List<HisAnticipateSupplyApproveLineSDO> Lines { get; set; }
    }

    /// <summary>
    /// Ke toan khong duyet (tra ve) phieu du tru cung ung (api/HisAnticipate/SupplyReturn)
    /// </summary>
    public class HisAnticipateSupplyReturnSDO
    {
        public long Id { get; set; }
        public long ModifyTime { get; set; }
        public string Reason { get; set; }
        /// <summary>
        /// SL duyet dang nhap do tren man hinh (khong bat buoc), chi ghi vao nhat ky tac dong, khong luu vao phieu
        /// </summary>
        public List<HisAnticipateSupplyApproveLineSDO> Lines { get; set; }
    }

    /// <summary>
    /// Ket qua cac api cung ung cua phieu du tru: phieu sau khi luu kem dong
    /// </summary>
    public class HisAnticipateSupplyResultSDO
    {
        public V_HIS_ANTICIPATE Anticipate { get; set; }
        public List<V_HIS_ANTICIPATE_METY> Medicines { get; set; }
        public List<V_HIS_ANTICIPATE_MATY> Materials { get; set; }
    }

    /// <summary>
    /// Dau vao so tham khao khi lap du tru cung ung (api/HisAnticipate/GetSupplyReference)
    /// </summary>
    public class HisAnticipateSupplyReferenceFilter
    {
        public long MediStockId { get; set; }
        /// <summary>
        /// Ky dang lap = ngay 01 cua thang, yyyyMM01000000
        /// </summary>
        public long SupplyPeriod { get; set; }
        public List<long> MedicineTypeIds { get; set; }
        public List<long> MaterialTypeIds { get; set; }
    }

    /// <summary>
    /// So tham khao cua 1 mat hang khi lap du tru cung ung
    /// </summary>
    public class HisAnticipateSupplyReferenceSDO
    {
        public long TypeId { get; set; }
        public bool IsMaterial { get; set; }
        /// <summary>
        /// Ton cac kho chan trong pham vi + cac kho le khai bao (ton so)
        /// </summary>
        public decimal TotalInStock { get; set; }
        /// <summary>
        /// Thoi diem lay so ton
        /// </summary>
        public long StockTime { get; set; }
        /// <summary>
        /// Xuat kho le cho benh nhan theo thang thuc xuat; thang 1 xa nhat, thang 3 gan nhat
        /// </summary>
        public decimal ExpMonth1 { get; set; }
        public decimal ExpMonth2 { get; set; }
        public decimal ExpMonth3 { get; set; }
        /// <summary>
        /// Thang tuong ung, dang yyyyMM01000000
        /// </summary>
        public long Month1 { get; set; }
        public long Month2 { get; set; }
        public long Month3 { get; set; }
        /// <summary>
        /// Tong SL duyet cua thang gan nhat (truoc ky dang lap) co phieu da duyet cua cung mat hang + kho
        /// </summary>
        public decimal LastApprovedAmount { get; set; }
        /// <summary>
        /// Thang duyet duoc lay lam ky tham khao, dang yyyyMM01000000; trong khi chua co phieu nao duoc duyet
        /// </summary>
        public long? LastApprovedMonth { get; set; }
        /// <summary>
        /// Phan xin chua duoc duyet cua cac phieu trong thang tham khao: tong max(0, SL xin - SL duyet)
        /// </summary>
        public decimal LastUnapprovedAmount { get; set; }
    }
}
