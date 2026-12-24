using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Dau vao so du cung ung (api/HisSupplyOrder/GetBalance)
    /// </summary>
    public class HisSupplyOrderBalanceFilter
    {
        public long MediStockId { get; set; }
        public List<long> MedicineTypeIds { get; set; }
        public List<long> MaterialTypeIds { get; set; }
    }

    /// <summary>
    /// So du cung ung cua 1 mat hang tai 1 kho, cong don khong theo ky
    /// </summary>
    public class HisSupplyOrderBalanceSDO
    {
        public long TypeId { get; set; }
        public bool IsMaterial { get; set; }
        /// <summary>
        /// F: tong SL duyet cac phieu du tru cung ung da duyet
        /// </summary>
        public decimal ApprovedAmount { get; set; }
        /// <summary>
        /// O: tong so luong cac dong don da xac nhan dat
        /// </summary>
        public decimal OrderedAmount { get; set; }
        /// <summary>
        /// R = F - O (co the am khi da dat vuot)
        /// </summary>
        public decimal RemainAmount { get; set; }
        /// <summary>
        /// N: hang moi, tong luong cac dong phieu nhap NCC co don doi chieu cua kho, phieu o Yeu cau hoac Da duyet
        /// </summary>
        public decimal NewAmount { get; set; }
    }

    /// <summary>
    /// Dau vao lay mat hang cua kho cho man Lap don dat hang (api/HisSupplyOrder/GetItemOfStock)
    /// </summary>
    public class HisSupplyOrderItemOfStockFilter
    {
        public long MediStockId { get; set; }
        /// <summary>
        /// Dau ky, dang yyyyMMdd000000
        /// </summary>
        public long FromTime { get; set; }
        /// <summary>
        /// Cuoi ky, dang yyyyMMdd235959
        /// </summary>
        public long ToTime { get; set; }
    }

    /// <summary>
    /// 1 mat hang cua kho kem cac luong de nguoi dung quyet dinh dat bao nhieu
    /// </summary>
    public class HisSupplyOrderItemOfStockSDO
    {
        public long TypeId { get; set; }
        public bool IsMaterial { get; set; }
        /// <summary>
        /// Ton kho hien tai
        /// </summary>
        public decimal InStockAmount { get; set; }
        /// <summary>
        /// Co so toi da cua mat hang tai kho
        /// </summary>
        public decimal? AlertMaxInStock { get; set; }
        /// <summary>
        /// Luong xuat trong ky
        /// </summary>
        public decimal ExpAmount { get; set; }
        /// <summary>
        /// Luong du tru trong ky (chi cac phieu du tru co trong khoang FromTime - ToTime)
        /// </summary>
        public decimal AnticipateAmount { get; set; }
        /// <summary>
        /// F: tong SL duyet cac phieu du tru da duyet, cong don khong theo ky
        /// </summary>
        public decimal ApprovedAmount { get; set; }
        /// <summary>
        /// O: tong so luong cac dong don da xac nhan dat
        /// </summary>
        public decimal OrderedAmount { get; set; }
        /// <summary>
        /// R = F - O
        /// </summary>
        public decimal RemainAmount { get; set; }
        /// <summary>
        /// N: luong hang moi dang ve
        /// </summary>
        public decimal NewAmount { get; set; }
        /// <summary>
        /// Cac nha cung cap dang co hop dong con hieu luc voi mat hang nay
        /// </summary>
        public List<long> ContractSupplierIds { get; set; }
        /// <summary>
        /// Mat hang co trong goi thau con hieu luc
        /// </summary>
        public bool IsInBid { get; set; }
        /// <summary>
        /// Mat hang nam trong danh muc cua kho (HIS_MEDI_STOCK_METY / HIS_MEDI_STOCK_MATY)
        /// </summary>
        public bool IsOfStock { get; set; }
    }

    /// <summary>
    /// 1 dong hang tren man Lap don dat hang (api/HisSupplyOrder/SaveDraft)
    /// </summary>
    public class HisSupplyOrderLineSDO
    {
        /// <summary>
        /// Id loai thuoc hoac loai vat tu
        /// </summary>
        public long TypeId { get; set; }
        public bool IsMaterial { get; set; }
        public long SupplierId { get; set; }
        /// <summary>
        /// So luong le theo don vi tinh
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// So luong theo quy cach nguoi dung nhap (chi tham khao, may chu tinh lai = Amount / he so quy doi)
        /// </summary>
        public decimal? ImpUnitAmount { get; set; }
        /// <summary>
        /// Dong hang gap
        /// </summary>
        public bool IsUrgent { get; set; }
        /// <summary>
        /// Dong hang thau
        /// </summary>
        public bool IsBid { get; set; }
        /// <summary>
        /// Ghi chu rieng cua dong
        /// </summary>
        public string Note { get; set; }
    }

    /// <summary>
    /// Luu nhap / tach don: gom dong theo nha cung cap, moi nha cung cap 1 don nhap
    /// </summary>
    public class HisSupplyOrderSaveDraftSDO
    {
        public long MediStockId { get; set; }
        public List<HisSupplyOrderLineSDO> Lines { get; set; }
        /// <summary>
        /// Cac don nhap dang sua. Don cung nha cung cap duoc dung lai (giu so don), don khong con dong bi xoa
        /// </summary>
        public List<long> DraftOrderIds { get; set; }
        /// <summary>
        /// Ngay dat nguoi dung chon. Bo trong thi lay thoi diem luu
        /// </summary>
        public long? OrderTime { get; set; }
        /// <summary>
        /// Ghi chu chung cua don
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// Don va phien ban (MODIFY_TIME) da doc
    /// </summary>
    public class HisSupplyOrderVersionSDO
    {
        public long OrderId { get; set; }
        public long ModifyTime { get; set; }
    }

    /// <summary>
    /// Xac nhan dat (api/HisSupplyOrder/Confirm): moi don trong 1 lan goi cung thanh cong hoac cung that bai
    /// </summary>
    public class HisSupplyOrderConfirmSDO
    {
        public List<HisSupplyOrderVersionSDO> Orders { get; set; }
        /// <summary>
        /// true: nguoi dat da doc va dong y canh bao dat vuot so con lai
        /// </summary>
        public bool IsOverWarningConfirmed { get; set; }
    }

    /// <summary>
    /// Sua don da xac nhan dat (api/HisSupplyOrder/Change): luu phien ban cu roi ghi de don
    /// </summary>
    public class HisSupplyOrderChangeSDO
    {
        public long OrderId { get; set; }
        /// <summary>
        /// Phien ban don may tram dang giu, de chan 2 nguoi sua cung luc
        /// </summary>
        public long ModifyTime { get; set; }
        public long? OrderTime { get; set; }
        public string Description { get; set; }
        public List<HisSupplyOrderLineSDO> Lines { get; set; }
        /// <summary>
        /// true: nguoi dat da doc va dong y canh bao dat vuot so con lai
        /// </summary>
        public bool IsOverWarningConfirmed { get; set; }
    }

    /// <summary>
    /// Canh bao dat vuot so con lai cua 1 mat hang
    /// </summary>
    public class HisSupplyOrderOverWarningSDO
    {
        public long OrderId { get; set; }
        public string SupplyOrderCode { get; set; }
        public long TypeId { get; set; }
        public bool IsMaterial { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        /// <summary>
        /// So con lai duoc dat truoc dong nay (R, da tru cac dong cung mat hang dat truoc trong cung lan goi)
        /// </summary>
        public decimal RemainAmount { get; set; }
        public decimal OrderAmount { get; set; }
        public decimal OverAmount { get; set; }
    }

    /// <summary>
    /// Ket qua xac nhan dat. Co OverWarnings ma chua xac nhan canh bao thi khong luu, Orders rong
    /// </summary>
    public class HisSupplyOrderConfirmResultSDO
    {
        public List<HisSupplyOrderOverWarningSDO> OverWarnings { get; set; }
        public List<HisSupplyOrderResultSDO> Orders { get; set; }
    }

    /// <summary>
    /// Huy don da xac nhan dat (api/HisSupplyOrder/Cancel)
    /// </summary>
    public class HisSupplyOrderCancelSDO
    {
        public long OrderId { get; set; }
        public long ModifyTime { get; set; }
        public string CancelReason { get; set; }
    }

    /// <summary>
    /// Gui email don dat hang cho nha cung cap (api/HisSupplyOrder/SendMail)
    /// </summary>
    public class HisSupplyOrderSendMailSDO
    {
        public long OrderId { get; set; }
        /// <summary>
        /// Phien ban don may tram dang giu, de chan gui mail cho don vua bi nguoi khac sua
        /// </summary>
        public long? ModifyTime { get; set; }
        /// <summary>
        /// Nguoi nhan, nhieu dia chi cach nhau dau phay hoac cham phay
        /// </summary>
        public string ToEmail { get; set; }
        public string CcEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        /// <summary>
        /// Noi dung thu dang HTML. Co thi gui HTML, khong thi gui Body dang chu thuong
        /// </summary>
        public string BodyHtml { get; set; }
        public string AttachmentName { get; set; }
        /// <summary>
        /// Noi dung tep don dat hang (may tram xuat tu mau in), ma hoa base64
        /// </summary>
        public string AttachmentBase64 { get; set; }
        /// <summary>
        /// Dia chi nguoi gui, chi de hien thi va ghi nhat ky. May chu luon gui bang hop thu trong cau hinh
        /// </summary>
        public string FromEmail { get; set; }
        /// <summary>
        /// true: nguoi gui da doc va dong y canh bao (vi du don da gui mail roi)
        /// </summary>
        public bool IsOverWarningConfirmed { get; set; }
    }

    /// <summary>
    /// Hop thu gui di cua vien (api/HisSupplyOrder/GetMailSender). Khong bao gio tra mat khau ve may tram
    /// </summary>
    public class HisSupplyOrderMailSenderSDO
    {
        /// <summary>
        /// May chu da cau hinh du de gui mail
        /// </summary>
        public bool IsConfigured { get; set; }
        /// <summary>
        /// Dia chi hop thu gui di, chi de hien thi
        /// </summary>
        public string SenderEmail { get; set; }
    }

    /// <summary>
    /// Dau vao lay nhat ky gui mail cua 1 don (api/HisSupplyOrder/GetMailLog)
    /// </summary>
    public class HisSupplyOrderMailLogFilter
    {
        public long OrderId { get; set; }
    }

    /// <summary>
    /// Dong don dat hang kem thong tin mat hang va luong da ve / da nhap
    /// </summary>
    public class HisSupplyOrderDetailSDO
    {
        public long ID { get; set; }
        public long SUPPLY_ORDER_ID { get; set; }
        public long? MEDICINE_TYPE_ID { get; set; }
        public long? MATERIAL_TYPE_ID { get; set; }
        public decimal AMOUNT { get; set; }
        public decimal? IMP_UNIT_AMOUNT { get; set; }
        public decimal? IMP_UNIT_CONVERT_RATIO { get; set; }
        public decimal? IMP_PRICE { get; set; }
        public decimal? IMP_VAT_RATIO { get; set; }
        public decimal? REMAIN_AMOUNT_BEFORE { get; set; }
        public short? IS_URGENT { get; set; }
        public short? IS_BID { get; set; }
        public string NOTE { get; set; }
        public long? MODIFY_TIME { get; set; }

        public bool IS_MATERIAL { get; set; }
        public long TYPE_ID { get; set; }
        public string TYPE_CODE { get; set; }
        public string TYPE_NAME { get; set; }
        public string SERVICE_UNIT_CODE { get; set; }
        public string SERVICE_UNIT_NAME { get; set; }
        public string IMP_UNIT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string PACKING_TYPE_NAME { get; set; }

        /// <summary>
        /// Luong da ve: tong dong phieu nhap doi chieu don o Yeu cau / Da duyet
        /// </summary>
        public decimal ARRIVED_AMOUNT { get; set; }
        /// <summary>
        /// Luong da nhap: tong dong phieu nhap doi chieu don da thuc nhap
        /// </summary>
        public decimal IMPORTED_AMOUNT { get; set; }
    }

    /// <summary>
    /// Don dat hang kem dong
    /// </summary>
    public class HisSupplyOrderResultSDO
    {
        public V_HIS_SUPPLY_ORDER SupplyOrder { get; set; }
        public List<HisSupplyOrderDetailSDO> Details { get; set; }
        /// <summary>
        /// Canh bao dat vuot so con lai. Co canh bao ma chua xac nhan thi khong luu
        /// </summary>
        public List<HisSupplyOrderOverWarningSDO> OverWarnings { get; set; }
    }
}
