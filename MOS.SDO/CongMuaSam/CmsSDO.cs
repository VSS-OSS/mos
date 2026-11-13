using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    // Tich hop Cong mua sam (vCong 58605). Ten thuoc tinh PascalCase, khi tra ve
    // duoc tuan tu hoa camelCase va bo truong null (Tai lieu API tich hop HIS ban 0.3).

    public class CmsResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<T> Data { get; set; }

        public CmsResult()
        {
            this.Data = new List<T>();
        }
    }

    // ===================== Tham so =====================

    public class CmsWarehouseFilter
    {
        public bool? ActiveOnly { get; set; }
    }

    public class CmsUserFilter
    {
        public bool? ActiveOnly { get; set; }
        public string WarehouseCode { get; set; }
    }

    public class CmsMaterialFilter
    {
        public string Keyword { get; set; }
        public string ItemType { get; set; }
        public string WarehouseCode { get; set; }
        public string UpdatedFrom { get; set; }
        public List<string> ItemCodes { get; set; }
        public bool? ActiveOnly { get; set; }
        public int? MaxResults { get; set; }
        public int? Offset { get; set; }
    }

    public class CmsReceiptFilter
    {
        public string WarehouseCode { get; set; }
        public string ReceiptNumber { get; set; }
        public string ReceiptSubCode { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ReceiptType { get; set; }
    }

    public class CmsBidItemFilter
    {
        public string BidDecision { get; set; }
        public string ContractNumber { get; set; }
        public string TaxCode { get; set; }
        public int? MaxResults { get; set; }
        public int? Offset { get; set; }
    }

    public class CmsStockFilter
    {
        public List<string> ItemCodes { get; set; }
    }

    public class CmsStockMovementFilter
    {
        public List<string> ItemCodes { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string WarehouseCode { get; set; }
    }

    // ===================== Ket qua =====================

    public class CmsWarehouseTDO
    {
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string WarehouseType { get; set; }
        public bool Active { get; set; }
        public bool AllowSupplierImport { get; set; }
    }

    public class CmsUserTDO
    {
        public string UserCode { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool Active { get; set; }
        public List<string> WarehouseCodes { get; set; }
    }

    public class CmsMaterialTDO
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemType { get; set; }
        public string Unit { get; set; }
        public string ActiveIngredient { get; set; }
        public string Concentration { get; set; }
        public string DosageForm { get; set; }
        public string RouteOfAdministration { get; set; }
        public string RegistrationNumber { get; set; }
        public string ManufacturerName { get; set; }
        public string CountryName { get; set; }
        public string Packing { get; set; }
        public string GroupName { get; set; }
        public bool Active { get; set; }
        public string UpdatedAt { get; set; }
        public bool IsStopImport { get; set; }
        public string HisItemKind { get; set; }
    }

    public class CmsReceiptTDO
    {
        public string ReceiptType { get; set; }
        public string ReceiptNumber { get; set; }
        public string ParentReceiptNumber { get; set; }
        public string HisStatus { get; set; }
        public string ReceiptDate { get; set; }
        public string ImportedAt { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public string CreatedByCode { get; set; }
        public string CreatedByName { get; set; }
        public string LastModifiedAt { get; set; }
        public string ReceiptSubCode { get; set; }
        public string BuyerName { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string SupplierAddress { get; set; }
        public string TaxCode { get; set; }
        public string BidDecision { get; set; }
        public string ContractNumber { get; set; }
        public string DelivererName { get; set; }
        public string InvoiceSeries { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? TotalAmountAfterVAT { get; set; }
        public string Notes { get; set; }
        public List<CmsReceiptLineTDO> Materials { get; set; }
    }

    public class CmsReceiptLineTDO
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public decimal? ConversionRate { get; set; }
        public string ImportUnit { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public decimal UnitPriceAfterVat { get; set; }
        public string BidDecision { get; set; }
        public string ContractNumber { get; set; }
        public string BatchNumber { get; set; }
        public string ExpiryDate { get; set; }
        public string SerialNumber { get; set; }
        public string AccountCode { get; set; }
        public string ManufacturerName { get; set; }
        public string CountryName { get; set; }
        public string RegistrationNumber { get; set; }
        public string Concentration { get; set; }
        public bool IsComplimentary { get; set; }
        public string HisItemKind { get; set; }
    }

    public class CmsBidItemTDO
    {
        public string ItemCode { get; set; }
        public string HisBidLineCode { get; set; }
        public string ItemName { get; set; }
        public string ItemGroup { get; set; }
        public string Unit { get; set; }
        public string BaseUnit { get; set; }
        public decimal? ConversionRate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public decimal Amount { get; set; }
        public decimal? OptionalQuantity { get; set; }
        public bool IsAccompanying { get; set; }
        public bool Suspended { get; set; }
        public string SupplierName { get; set; }
        public string TaxCode { get; set; }
        public string BidDecision { get; set; }
        public string BidDecisionDate { get; set; }
        public string PackageCode { get; set; }
        public string LotCode { get; set; }
        public long? DecisionLineNo { get; set; }
        public string BrandName { get; set; }
        public string Manufacturer { get; set; }
        public string CountryOfOrigin { get; set; }
        // Thuoc
        public string ActiveIngredient { get; set; }
        public string ActiveIngredientCode { get; set; }
        public string Concentration { get; set; }
        public string DosageForm { get; set; }
        public string RouteOfAdministration { get; set; }
        public string PackagingSpecification { get; set; }
        public string RegistrationNumber { get; set; }
        public string DrugGroup { get; set; }
        public long? ShelfLifeMonths { get; set; }
        // Vat tu, hoa chat
        public string Specification { get; set; }
        public string Model { get; set; }
    }

    public class CmsStockTDO
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public decimal QuantityOnHand { get; set; }
        public decimal AvailableQuantity { get; set; }
        public string AsOf { get; set; }
    }

    public class CmsStockMovementTDO
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public decimal BeginningQuantity { get; set; }
        public decimal IncomingQuantity { get; set; }
        public decimal OutgoingQuantity { get; set; }
        public decimal EndingQuantity { get; set; }
        public decimal? EndingValue { get; set; }
        public decimal IncomingPurchaseQuantity { get; set; }
        public decimal OutgoingUsageQuantity { get; set; }
    }

    // ===================== Ket qua kiem tra cho man hinh HIS =====================

    public class CongMuaSamCheckResultSDO
    {
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public string Reason { get; set; }
        public bool IsConnected { get; set; }
    }

    // ===================== Hop dong goi Cong mua sam (Dac ta 6.3, 6.4) =====================

    public class CmsReceiptStatusTDO
    {
        public string receiptNumber { get; set; }
        public string receiptType { get; set; }
        public bool found { get; set; }
        public bool canEdit { get; set; }
        public bool canDelete { get; set; }
        public string reasonCode { get; set; }
        public string reason { get; set; }
    }

    public class CmsReceiptDeleteSDO
    {
        public string receiptNumber { get; set; }
        public string receiptType { get; set; }
        public string deletedByCode { get; set; }
        public string deletedAt { get; set; }
        public string reason { get; set; }
    }

    public class CmsReceiptDeleteResultTDO
    {
        public bool success { get; set; }
        public string receiptNumber { get; set; }
        public string message { get; set; }
        public List<CmsErrorTDO> errors { get; set; }
    }

    public class CmsErrorTDO
    {
        public string code { get; set; }
        public string message { get; set; }
    }
}
