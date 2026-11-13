using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Request tong hop so lieu du tru - THUOC.
    /// Tuong ung API POST /api/HisMediStockMety/GetForAnticipate (plugin AnticipateCreateV2, nut "Tinh").
    /// Tong hop theo tung loai thuoc tren pham vi cac kho da chon, gop toan vien trong 1 lan goi.
    /// </summary>
    public class HisMediStockMetyGetForAnticipateReqSDO
    {
        /// <summary>Danh sach kho (mac dinh tat ca kho thuoc pham vi nguoi dung). Toi thieu 1 kho.</summary>
        public List<long> MEDI_STOCK_IDs { get; set; }

        /// <summary>Dau ky, format yyyyMMddHHmmss. Bat buoc, phai &lt;= TO_TIME.</summary>
        public long FROM_TIME { get; set; }

        /// <summary>Cuoi ky, format yyyyMMddHHmmss. Bat buoc, phai &gt;= FROM_TIME.</summary>
        public long TO_TIME { get; set; }

        /// <summary>Loc theo ma thuoc (LIKE). Khong bat buoc.</summary>
        public string MEDICINE_TYPE_CODE { get; set; }

        /// <summary>Loc theo ten thuoc (LIKE). Khong bat buoc.</summary>
        public string MEDICINE_TYPE_NAME { get; set; }

        /// <summary>Loc trang thai kich hoat cua loai thuoc. Khong bat buoc.</summary>
        public short? IS_ACTIVE { get; set; }
    }

    /// <summary>
    /// Ket qua tong hop du tru - 1 dong / 1 loai thuoc (da gop tat ca kho da chon).
    /// </summary>
    public class HisMediStockMetyGetForAnticipateResultSDO
    {
        // --- Danh muc loai thuoc ---
        public long MEDICINE_TYPE_ID { get; set; }
        public string MEDICINE_TYPE_CODE { get; set; }
        public string MEDICINE_TYPE_NAME { get; set; }
        public string ACTIVE_INGR_BHYT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string UNIT_NAME { get; set; }
        public string USE_FORM_NAME { get; set; }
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

    // ================= SDO trung gian cho cac truy van raw-SQL (chi dung noi bo processor) =================

    /// <summary>
    /// Dong ket qua TRUNG GIAN (neutral) do <c>MediAnticipateSummaryProcessor</c> tra ve - dung chung
    /// cho ca Thuoc va Vat tu. Manager tung loai anh xa sang SDO cong khai rieng (MEDICINE_TYPE_* / MATERIAL_TYPE_*).
    /// </summary>
    public class MediAnticipateSummaryRowSDO
    {
        // --- Danh muc loai (trung tinh) ---
        public long TYPE_ID { get; set; }
        public string TYPE_CODE { get; set; }
        public string TYPE_NAME { get; set; }
        /// <summary>Hoat chat BHYT - chi co o Thuoc, Vat tu luon null.</summary>
        public string ACTIVE_INGR_BHYT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string UNIT_NAME { get; set; }
        /// <summary>Duong dung - chi co o Thuoc, Vat tu luon null.</summary>
        public string USE_FORM_NAME { get; set; }
        public string MANUFACTURER_NAME { get; set; }
        public string PRODUCER_NAME { get; set; }
        public string SUPPLIER_NAME { get; set; }

        // --- So lieu thau ---
        public decimal BID_AMOUNT { get; set; }
        public decimal BID_IMPORTED_AMOUNT { get; set; }
        public decimal BID_REMAIN_AMOUNT { get; set; }

        // --- Bien dong ton trong ky ---
        public decimal OPEN_QUANTITY { get; set; }
        public decimal NEW_IMPORT_QUANTITY { get; set; }
        public decimal USED_QUANTITY { get; set; }
        public decimal CLOSE_QUANTITY { get; set; }

        // --- Xuat nhieu nhat ---
        public decimal MAX_EXPORT_QUANTITY { get; set; }
        public int MAX_EXPORT_MONTH { get; set; }

        // --- Gia ---
        public decimal EXP_PRICE_VAT { get; set; }
    }

    /// <summary>Khung dong ket qua: danh muc loai thuoc (con ton hoac co phat sinh).</summary>
    public class MediAnticipateBaseRowSDO
    {
        public long TYPE_ID { get; set; }
        public string TYPE_CODE { get; set; }
        public string TYPE_NAME { get; set; }
        public string ACTIVE_INGR_BHYT_NAME { get; set; }
        public string CONCENTRA { get; set; }
        public string UNIT_NAME { get; set; }
        public string USE_FORM_NAME { get; set; }
        public string MANUFACTURER_NAME { get; set; }
    }

    /// <summary>Dong tong hop GROUP BY theo loai (SUM so luong).</summary>
    public class MediAnticipateTypeAggrSDO
    {
        public long TYPE_ID { get; set; }
        public decimal QUANTITY { get; set; }
    }

    /// <summary>Dong tong hop GROUP BY theo (loai, thang duong lich) - phuc vu "xuat nhieu nhat".</summary>
    public class MediAnticipateMonthAggrSDO
    {
        public long TYPE_ID { get; set; }
        /// <summary>Thang duong lich dang yyyyMM (vd 202607). Kieu decimal de an toan mapping tu FLOOR (Oracle NUMBER).</summary>
        public decimal? YM { get; set; }
        public decimal QUANTITY { get; set; }
    }

    /// <summary>Dong thau (raw) cua 1 loai thuoc tren 1 goi thau con hieu luc.</summary>
    public class MediAnticipateBidRowSDO
    {
        public long TYPE_ID { get; set; }
        public long BID_ID { get; set; }
        /// <summary>SL trung thau cua dong thau nay.</summary>
        public decimal AMOUNT { get; set; }
        /// <summary>Da nhap theo thau (SUM theo BID_ID + MEDICINE_TYPE_ID, giong nhau moi dong cung (bid,type)).</summary>
        public decimal? IN_AMOUNT { get; set; }
        public decimal? IMP_PRICE { get; set; }
        public decimal? IMP_VAT_RATIO { get; set; }
        public long? VALID_FROM_TIME { get; set; }
        public string SUPPLIER_NAME { get; set; }
    }
}
