using System;

namespace MOS.MANAGER.CongMuaSam
{
    // Dong ket qua tho cua cac cau SQL (alias VIET HOA trung ten thuoc tinh).
    // Moi cot so deu CAST tuong minh: ID/co/thoi gian -> NUMBER(18,0) (long), so luong/tien -> NUMBER(30,6) (decimal).

    public class CmsWarehouseRaw
    {
        public long? ID { get; set; }
        public long? ROOM_ID { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public long? IS_ACTIVE { get; set; }
        public long? IS_CABINET { get; set; }
        public long? IS_BUSINESS { get; set; }
        public long? IS_DRUG_STORE { get; set; }
        public long? DO_NOT_IMP_MEDICINE { get; set; }
        public long? DO_NOT_IMP_MATERIAL { get; set; }
        public long? IS_ALLOW_IMP_SUPPLIER { get; set; }
    }

    public class CmsEmployeeRaw
    {
        public string LOGINNAME { get; set; }
        public string USERNAME { get; set; }
        public string TITLE { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string EMAIL { get; set; }
        public string MOBILE { get; set; }
        public long? IS_ACTIVE { get; set; }
    }

    public class CmsUserStockRaw
    {
        public string LOGINNAME { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
    }

    public class CmsMaterialRaw
    {
        public string KIND { get; set; }
        public long? ID { get; set; }
        public string ITEM_CODE { get; set; }
        public string ITEM_NAME { get; set; }
        public string UNIT_NAME { get; set; }
        public string ACTIVE_INGR { get; set; }
        public string CONCENTRA { get; set; }
        public string DOSAGE_FORM { get; set; }
        public string USE_FORM { get; set; }
        public string REGISTER_NUMBER { get; set; }
        public string MANUFACTURER_NAME { get; set; }
        public string NATIONAL_NAME { get; set; }
        public string PACKING_TYPE_NAME { get; set; }
        public string PARENT_NAME { get; set; }
        public long? IS_ACTIVE { get; set; }
        public long? IS_STOP_IMP { get; set; }
        public long? IS_CHEMICAL { get; set; }
        public long? MODIFY_TIME { get; set; }
    }

    public class CmsReceiptRaw
    {
        public long? ID { get; set; }
        public string CODE { get; set; }
        public string SUB_CODE { get; set; }
        public long? STT_ID { get; set; }
        public long? DONE_TIME { get; set; }
        public long? APPROVAL_TIME { get; set; }
        public long? CREATE_TIME { get; set; }
        public long? MODIFY_TIME { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public string REQ_LOGINNAME { get; set; }
        public string REQ_USERNAME { get; set; }
        public string RECEIVER_USERNAME { get; set; }
        public decimal? DISCOUNT { get; set; }
        public string ADDRESS { get; set; }
        public string TAX_CODE { get; set; }
        public string CONTRACT_CODE { get; set; }
        public string DELIVERER { get; set; }
        public string INVOICE_SYMBOL { get; set; }
        public string DOCUMENT_NUMBER { get; set; }
        public long? DOCUMENT_DATE { get; set; }
        public decimal? DOCUMENT_PRICE { get; set; }
        public decimal? DOCUMENT_VAT_PRICE { get; set; }
        public string DESCRIPTION { get; set; }
        public string PARENT_CODE { get; set; }
    }

    public class CmsReceiptLineRaw
    {
        public long? PARENT_ID { get; set; }
        public string KIND { get; set; }
        public string ITEM_CODE { get; set; }
        public string ITEM_NAME { get; set; }
        public string UNIT_NAME { get; set; }
        public decimal? AMOUNT { get; set; }
        public decimal? PRICE { get; set; }
        public decimal? VAT_RATIO { get; set; }
        public decimal? CONVERT_RATIO { get; set; }
        public string IMP_UNIT_NAME { get; set; }
        public string BID_NUMBER { get; set; }
        public string CONTRACT_CODE { get; set; }
        public string PACKAGE_NUMBER { get; set; }
        public long? EXPIRED_DATE { get; set; }
        public string SERIAL_NUMBER { get; set; }
        public string RECORDING_TRANSACTION { get; set; }
        public string MANUFACTURER_NAME { get; set; }
        public string NATIONAL_NAME { get; set; }
        public string REGISTER_NUMBER { get; set; }
        public string CONCENTRA { get; set; }
        public string IMP_SOURCE_CODE { get; set; }
        public long? LINE_MODIFY_TIME { get; set; }
        public long? LOT_MODIFY_TIME { get; set; }
    }

    public class CmsBidLineRaw
    {
        public string KIND { get; set; }
        public string ITEM_CODE { get; set; }
        public string LINE_CODE { get; set; }
        public string ITEM_NAME { get; set; }
        public long? IS_CHEMICAL { get; set; }
        public string BASE_UNIT { get; set; }
        public string IMP_UNIT { get; set; }
        public decimal? CONVERT_RATIO { get; set; }
        public decimal? AMOUNT { get; set; }
        public decimal? ADJUST_AMOUNT { get; set; }
        public decimal? IMP_PRICE { get; set; }
        public decimal? IMP_VAT_RATIO { get; set; }
        public decimal? IMP_MORE_RATIO { get; set; }
        public long? LINE_ACTIVE { get; set; }
        public long? BID_ACTIVE { get; set; }
        public string SUPPLIER_NAME { get; set; }
        public string TAX_CODE { get; set; }
        public string BID_NUMBER { get; set; }
        public long? VALID_FROM_TIME { get; set; }
        public string BID_PACKAGE_CODE { get; set; }
        public string BATCH_DIVISION_CODE { get; set; }
        public string BID_NUM_ORDER { get; set; }
        public string BRAND_NAME { get; set; }
        public string MANUFACTURER_NAME { get; set; }
        public string NATIONAL_NAME { get; set; }
        public string ACTIVE_INGR_NAME { get; set; }
        public string ACTIVE_INGR_CODE { get; set; }
        public string CONCENTRA { get; set; }
        public string DOSAGE_FORM { get; set; }
        public string USE_FORM { get; set; }
        public string PACKING_TYPE_NAME { get; set; }
        public string REGISTER_NUMBER { get; set; }
        public string BID_GROUP_CODE { get; set; }
        public long? MONTH_LIFESPAN { get; set; }
        public string TECHNICAL_SPEC { get; set; }
        public string MODEL_CODE { get; set; }
    }

    public class CmsItemRaw
    {
        public string KIND { get; set; }
        public long? ID { get; set; }
        public string ITEM_CODE { get; set; }
        public string ITEM_NAME { get; set; }
        public string UNIT_NAME { get; set; }
        public decimal? CATALOG_PRICE { get; set; }
    }

    public class CmsTypeQtyRaw
    {
        public long? TYPE_ID { get; set; }
        public long? GROUP_ID { get; set; }
        public long? FLAG { get; set; }
        public decimal? QTY { get; set; }
        public decimal? QTY2 { get; set; }
    }

    public class CmsTypePriceRaw
    {
        public long? TYPE_ID { get; set; }
        public decimal? PRICE { get; set; }
        public long? IMP_TIME { get; set; }
    }

    public class CmsIdRaw
    {
        public long? ID { get; set; }
    }
}
