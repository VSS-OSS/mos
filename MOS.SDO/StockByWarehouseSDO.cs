using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Request tra cuu ton kho thuoc theo ky - chieu doc (tung kho la 1 hang).
    /// Tuong ung API POST /api/HisMedicineType/GetStockByWarehouseVertical
    /// </summary>
    public class HisMedicineTypeStockByWarehouseReqSDO
    {
        /// <summary>Ma loai thuoc can tra cuu (bat buoc, > 0).</summary>
        public long MEDICINE_TYPE_ID { get; set; }

        /// <summary>Danh sach kho can loc; rong/null = tat ca kho dang hoat dong.</summary>
        public List<long> MEDI_STOCK_IDs { get; set; }

        /// <summary>Thoi diem bat dau ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? FROM_TIME { get; set; }

        /// <summary>Thoi diem ket thuc ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? TO_TIME { get; set; }
    }

    /// <summary>
    /// Request tra cuu ton kho vat tu theo ky - chieu doc (tung kho la 1 hang).
    /// Tuong ung API POST /api/HisMaterialType/GetStockByWarehouseVertical
    /// </summary>
    public class HisMaterialTypeStockByWarehouseReqSDO
    {
        /// <summary>Ma loai vat tu can tra cuu (bat buoc, > 0).</summary>
        public long MATERIAL_TYPE_ID { get; set; }

        /// <summary>Danh sach kho can loc; rong/null = tat ca kho dang hoat dong.</summary>
        public List<long> MEDI_STOCK_IDs { get; set; }

        /// <summary>Thoi diem bat dau ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? FROM_TIME { get; set; }

        /// <summary>Thoi diem ket thuc ky, format yyyyMMddHHmmss. Khong bat buoc.</summary>
        public long? TO_TIME { get; set; }
    }

    /// <summary>
    /// Ket qua ton kho theo ky cua 1 loai thuoc/vat tu tai 1 kho (1 hang / 1 kho).
    /// Dung chung cho ca API thuoc va vat tu.
    /// </summary>
    public class StockByWarehouseResultSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public string MEDI_STOCK_NAME { get; set; }
        public string MEDI_STOCK_CODE { get; set; }

        /// <summary>Ton dau ky.</summary>
        public decimal OPEN_QUANTITY { get; set; }

        /// <summary>Tong nhap trong ky.</summary>
        public decimal IN_QUANTITY { get; set; }

        /// <summary>Tong xuat trong ky.</summary>
        public decimal OUT_QUANTITY { get; set; }

        /// <summary>Ton cuoi ky.</summary>
        public decimal CLOSE_QUANTITY { get; set; }
    }

    /// <summary>
    /// Dong ket qua trung gian cho cac truy van tong hop GROUP BY theo kho.
    /// </summary>
    public class StockByWarehouseAggrSDO
    {
        public long MEDI_STOCK_ID { get; set; }
        public decimal QUANTITY { get; set; }
    }
}
