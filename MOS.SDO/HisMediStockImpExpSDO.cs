using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Request ton kho nhap xuat ton - THUOC.
    /// Tuong ung API POST /api/HisMediStockMety/GetWithImpExp
    /// </summary>
    public class HisMediStockMetyImpExpReqSDO
    {
        /// <summary>Danh sach ma kho can tra cuu (bat buoc, toi thieu 1 kho).</summary>
        public List<long> MEDI_STOCK_IDs { get; set; }

        /// <summary>Thoi diem bat dau ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? FROM_TIME { get; set; }

        /// <summary>Thoi diem ket thuc ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? TO_TIME { get; set; }

        /// <summary>Loc theo ma thuoc (LIKE, khong phan biet hoa thuong). Khong bat buoc.</summary>
        public string MEDICINE_TYPE_CODE { get; set; }

        /// <summary>Loc theo ten thuoc (LIKE, khong phan biet hoa thuong). Khong bat buoc.</summary>
        public string MEDICINE_TYPE_NAME { get; set; }

        /// <summary>Loc theo trang thai kich hoat cua cau hinh kho-thuoc. Khong bat buoc.</summary>
        public short? IS_ACTIVE { get; set; }
    }

    /// <summary>
    /// Request ton kho nhap xuat ton - VAT TU.
    /// Tuong ung API POST /api/HisMediStockMaty/GetWithImpExp
    /// </summary>
    public class HisMediStockMatyImpExpReqSDO
    {
        /// <summary>Danh sach ma kho can tra cuu (bat buoc, toi thieu 1 kho).</summary>
        public List<long> MEDI_STOCK_IDs { get; set; }

        /// <summary>Thoi diem bat dau ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? FROM_TIME { get; set; }

        /// <summary>Thoi diem ket thuc ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? TO_TIME { get; set; }

        /// <summary>Loc theo ma vat tu (LIKE, khong phan biet hoa thuong). Khong bat buoc.</summary>
        public string MATERIAL_TYPE_CODE { get; set; }

        /// <summary>Loc theo ten vat tu (LIKE, khong phan biet hoa thuong). Khong bat buoc.</summary>
        public string MATERIAL_TYPE_NAME { get; set; }

        /// <summary>Loc theo trang thai kich hoat cua cau hinh kho-vat tu. Khong bat buoc.</summary>
        public short? IS_ACTIVE { get; set; }
    }

    /// <summary>Ket qua ton kho nhap xuat ton - THUOC (1 hang / 1 cap kho x thuoc).</summary>
    public class HisMediStockMetyImpExpResultSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public long MEDICINE_TYPE_ID { get; set; }
        public string MEDICINE_TYPE_CODE { get; set; }
        public string MEDICINE_TYPE_NAME { get; set; }
        public string ACTIVE_INGR_BHYT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string PACKING_TYPE_NAME { get; set; }
        public string USE_FORM_NAME { get; set; }
        public string UNIT_NAME { get; set; }

        /// <summary>Don gia nhap (gia lo nhap gan nhat con ton; fallback gia danh muc neu khong con lo).</summary>
        public decimal IMP_PRICE { get; set; }

        /// <summary>So luong ton hien tai.</summary>
        public decimal AMOUNT { get; set; }

        /// <summary>Tong so luong nhap trong ky [FROM_TIME, TO_TIME].</summary>
        public decimal TOTAL_IMP_QUANTITY { get; set; }

        /// <summary>Tong so luong xuat trong ky [FROM_TIME, TO_TIME].</summary>
        public decimal TOTAL_EXP_QUANTITY { get; set; }

        /// <summary>Ton cuoi ky (tinh den TO_TIME).</summary>
        public decimal CLOSE_QUANTITY { get; set; }
    }

    /// <summary>Ket qua ton kho nhap xuat ton - VAT TU (1 hang / 1 cap kho x vat tu).</summary>
    public class HisMediStockMatyImpExpResultSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public long MATERIAL_TYPE_ID { get; set; }
        public string MATERIAL_TYPE_CODE { get; set; }
        public string MATERIAL_TYPE_NAME { get; set; }
        public string UNIT_NAME { get; set; }

        /// <summary>Don gia nhap (gia lo nhap gan nhat con ton; fallback gia danh muc neu khong con lo).</summary>
        public decimal IMP_PRICE { get; set; }

        /// <summary>So luong ton hien tai.</summary>
        public decimal AMOUNT { get; set; }

        /// <summary>Tong so luong nhap trong ky [FROM_TIME, TO_TIME].</summary>
        public decimal TOTAL_IMP_QUANTITY { get; set; }

        /// <summary>Tong so luong xuat trong ky [FROM_TIME, TO_TIME].</summary>
        public decimal TOTAL_EXP_QUANTITY { get; set; }

        /// <summary>Ton cuoi ky (tinh den TO_TIME).</summary>
        public decimal CLOSE_QUANTITY { get; set; }
    }

    /// <summary>
    /// Hang ket qua noi bo dung chung cho ca thuoc va vat tu (superset).
    /// Manager se chieu sang SDO output tuong ung tung loai.
    /// </summary>
    public class StockImpExpRowSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public long TYPE_ID { get; set; }
        public string TYPE_CODE { get; set; }
        public string TYPE_NAME { get; set; }
        public string ACTIVE_INGR_BHYT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string PACKING_TYPE_NAME { get; set; }
        public string USE_FORM_NAME { get; set; }
        public string UNIT_NAME { get; set; }
        public decimal IMP_PRICE { get; set; }
        public decimal AMOUNT { get; set; }
        public decimal TOTAL_IMP_QUANTITY { get; set; }
        public decimal TOTAL_EXP_QUANTITY { get; set; }
        public decimal CLOSE_QUANTITY { get; set; }
    }

    /// <summary>Dong ket qua tho cho truy van danh sach goc kho x loai (join view loai).</summary>
    public class StockImpExpBaseRowSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public string MEDI_STOCK_CODE { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public long TYPE_ID { get; set; }
        public string TYPE_CODE { get; set; }
        public string TYPE_NAME { get; set; }
        public string ACTIVE_INGR_BHYT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string PACKING_TYPE_NAME { get; set; }
        public string USE_FORM_NAME { get; set; }
        public string UNIT_NAME { get; set; }
        public Nullable<decimal> CATALOG_IMP_PRICE { get; set; }
    }

    /// <summary>Dong ket qua tho cho truy van tong hop GROUP BY (kho, loai).</summary>
    public class StockTypeAggrSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public long TYPE_ID { get; set; }
        public decimal QUANTITY { get; set; }
    }

    /// <summary>Dong ket qua tho cho truy van lo ton hien tai (BEAN): so luong + gia + thoi diem nhap.</summary>
    public class StockTypeBeanSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public long TYPE_ID { get; set; }
        public decimal AMOUNT { get; set; }
        public Nullable<decimal> IMP_PRICE { get; set; }
        public Nullable<long> IMP_TIME { get; set; }
    }
}
