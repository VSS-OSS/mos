namespace MOS.SDO
{
    using System.Collections.Generic;

    /// <summary>
    /// Request tong hop so lieu du tru - VAT TU.
    /// Tuong ung API POST /api/HisMediStockMaty/GetForAnticipate (plugin AnticipateCreateV2, nut "Tinh", loai Vat tu).
    /// Cung logic 3.1.1 Thuoc, doi nguon du lieu sang bang vat tu. Tong hop theo tung loai vat tu tren
    /// pham vi cac kho da chon, gop toan vien trong 1 lan goi.
    /// </summary>
    public class HisMediStockMatyGetForAnticipateReqSDO
    {
        /// <summary>Danh sach kho (mac dinh tat ca kho thuoc pham vi nguoi dung). Toi thieu 1 kho.</summary>
        public List<long> MEDI_STOCK_IDs { get; set; }

        /// <summary>Dau ky, format yyyyMMddHHmmss. Bat buoc, phai &lt;= TO_TIME.</summary>
        public long FROM_TIME { get; set; }

        /// <summary>Cuoi ky, format yyyyMMddHHmmss. Bat buoc, phai &gt;= FROM_TIME.</summary>
        public long TO_TIME { get; set; }

        /// <summary>Loc theo ma vat tu (LIKE). Khong bat buoc.</summary>
        public string MATERIAL_TYPE_CODE { get; set; }

        /// <summary>Loc theo ten vat tu (LIKE). Khong bat buoc.</summary>
        public string MATERIAL_TYPE_NAME { get; set; }

        /// <summary>Loc trang thai kich hoat cua loai vat tu. Khong bat buoc.</summary>
        public short? IS_ACTIVE { get; set; }
    }

    /// <summary>
    /// Ket qua tong hop du tru - 1 dong / 1 loai vat tu (da gop tat ca kho da chon).
    /// Giong 3.1.1 Thuoc, thay MEDICINE_TYPE_* -&gt; MATERIAL_TYPE_*. Vat tu khong co "hoat chat BHYT"
    /// va "duong dung" (schema danh muc vat tu khong co cac cot nay) nen khong bao gom.
    /// </summary>
    public class HisMediStockMatyGetForAnticipateResultSDO
    {
        // --- Danh muc loai vat tu ---
        public long MATERIAL_TYPE_ID { get; set; }
        public string MATERIAL_TYPE_CODE { get; set; }
        public string MATERIAL_TYPE_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string UNIT_NAME { get; set; }
        public string MANUFACTURER_NAME { get; set; }
        public string PRODUCER_NAME { get; set; }
        public string SUPPLIER_NAME { get; set; }

        // --- So lieu thau (gop tat ca thau con hieu luc cua loai) ---
        /// <summary>SL thau = tong SL trung thau.</summary>
        public decimal BID_AMOUNT { get; set; }
        /// <summary>So lieu thau da nhap tu NCC theo thau.</summary>
        public decimal BID_IMPORTED_AMOUNT { get; set; }
        /// <summary>Thau con lai = SL thau - da nhap.</summary>
        public decimal BID_REMAIN_AMOUNT { get; set; }

        // --- Bien dong ton trong ky (gop tat ca kho) ---
        /// <summary>Ton dau (tai FROM_TIME).</summary>
        public decimal OPEN_QUANTITY { get; set; }
        /// <summary>Nhap moi tu NCC trong ky.</summary>
        public decimal NEW_IMPORT_QUANTITY { get; set; }
        /// <summary>So su dung (loai tru chuyen kho + hao phi khoa phong).</summary>
        public decimal USED_QUANTITY { get; set; }
        /// <summary>Ton cuoi = Ton dau + Nhap moi - So su dung.</summary>
        public decimal CLOSE_QUANTITY { get; set; }

        // --- Xuat nhieu nhat ---
        /// <summary>SL xuat cua thang cao nhat.</summary>
        public decimal MAX_EXPORT_QUANTITY { get; set; }
        /// <summary>Thang co SL xuat cao nhat (1-12).</summary>
        public int MAX_EXPORT_MONTH { get; set; }

        // --- Gia ---
        /// <summary>Gia sau VAT = gia thau x (1 + VAT thau).</summary>
        public decimal EXP_PRICE_VAT { get; set; }
    }
}
