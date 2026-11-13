using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.StockByWarehouse
{
    /// <summary>Loai doi tuong tra cuu ton kho.</summary>
    public enum StockMediType
    {
        Medicine,
        Material
    }

    /// <summary>
    /// Service dung chung tinh ton kho theo ky (ton dau / nhap / xuat / ton cuoi) cho
    /// 1 loai thuoc hoac vat tu tai tat ca cac kho - tham so hoa theo loai de tranh duplicate.
    ///
    /// Cach tinh (neo theo ton hien tai):
    ///   - CLOSE = ton hien tai (BEAN) - bien dong nhap sau TO_TIME + bien dong xuat sau TO_TIME.
    ///             Khong co TO_TIME => CLOSE = ton hien tai.
    ///   - IN / OUT = tong nhap / xuat da duyet trong khoang [FROM_TIME, TO_TIME]. Khong co FROM_TIME => 0.
    ///   - OPEN = CLOSE - IN + OUT (dam bao nhat quan 4 cot).
    /// </summary>
    public class StockByWarehouseProcessor : BusinessBase
    {
        // Gioi han khoang thoi gian tra cuu toi da: 5 nam (~1826 ngay).
        private const long MAX_RANGE_DAYS = 1826;

        private readonly StockMediType mediType;

        public StockByWarehouseProcessor(CommonParam param, StockMediType mediType)
            : base(param)
        {
            this.mediType = mediType;
        }

        // Cau hinh bang / cot theo loai (thuoc / vat tu)
        private string BeanTable { get { return mediType == StockMediType.Medicine ? "HIS_MEDICINE_BEAN" : "HIS_MATERIAL_BEAN"; } }
        private string BeanTypeColumn { get { return mediType == StockMediType.Medicine ? "TDL_MEDICINE_TYPE_ID" : "TDL_MATERIAL_TYPE_ID"; } }
        private string ImpView { get { return mediType == StockMediType.Medicine ? "V_HIS_IMP_MEST_MEDICINE" : "V_HIS_IMP_MEST_MATERIAL"; } }
        private string ExpView { get { return mediType == StockMediType.Medicine ? "V_HIS_EXP_MEST_MEDICINE" : "V_HIS_EXP_MEST_MATERIAL"; } }
        private string ViewTypeColumn { get { return mediType == StockMediType.Medicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID"; } }

        public List<StockByWarehouseResultSDO> Process(long typeId, List<long> mediStockIds, long? fromTime, long? toTime)
        {
            // 1. Validate du lieu dau vao
            if (!Validate(typeId, fromTime, toTime))
            {
                return null;
            }

            // 2. Chuan hoa danh sach kho: rong => tat ca kho dang hoat dong
            List<HIS_MEDI_STOCK> stocks = GetActiveStocks(mediStockIds);
            if (!IsNotNullOrEmpty(stocks))
            {
                return new List<StockByWarehouseResultSDO>();
            }

            // 3. Ton hien tai theo kho (tu BEAN)
            Dictionary<long, decimal> currentByStock = SumBeanByStock(typeId);

            // 4. Bien dong da duyet SAU TO_TIME (de quy nguoc ve ton cuoi ky)
            Dictionary<long, decimal> inAfterTo = new Dictionary<long, decimal>();
            Dictionary<long, decimal> outAfterTo = new Dictionary<long, decimal>();
            if (toTime.HasValue)
            {
                inAfterTo = SumByStock(true, typeId, null, null, toTime);
                outAfterTo = SumByStock(false, typeId, null, null, toTime);
            }

            // 5. Nhap / xuat da duyet trong ky [FROM_TIME, TO_TIME] (chi tinh khi co FROM_TIME)
            Dictionary<long, decimal> inInPeriod = new Dictionary<long, decimal>();
            Dictionary<long, decimal> outInPeriod = new Dictionary<long, decimal>();
            if (fromTime.HasValue)
            {
                inInPeriod = SumByStock(true, typeId, fromTime, toTime, null);
                outInPeriod = SumByStock(false, typeId, fromTime, toTime, null);
            }

            // 6. Tinh 4 cot cho tung kho (gom ca kho co gia tri = 0)
            List<StockByWarehouseResultSDO> result = new List<StockByWarehouseResultSDO>();
            foreach (var stock in stocks)
            {
                decimal current = GetValue(currentByStock, stock.ID);
                decimal closeQty = toTime.HasValue
                    ? current - GetValue(inAfterTo, stock.ID) + GetValue(outAfterTo, stock.ID)
                    : current;
                decimal inQty = GetValue(inInPeriod, stock.ID);
                decimal outQty = GetValue(outInPeriod, stock.ID);
                decimal openQty = closeQty - inQty + outQty;

                result.Add(new StockByWarehouseResultSDO
                {
                    MEDI_STOCK_ID = stock.ID,
                    MEDI_STOCK_CODE = stock.MEDI_STOCK_CODE,
                    MEDI_STOCK_NAME = stock.MEDI_STOCK_NAME,
                    OPEN_QUANTITY = openQty,
                    IN_QUANTITY = inQty,
                    OUT_QUANTITY = outQty,
                    CLOSE_QUANTITY = closeQty
                });
            }

            // mac dinh sap xep theo ten kho
            return result.OrderBy(o => o.MEDI_STOCK_NAME).ToList();
        }

        private bool Validate(long typeId, long? fromTime, long? toTime)
        {
            // 1. Loai thuoc/vat tu bat buoc, > 0
            if (typeId <= 0)
            {
                MessageUtil.SetMessage(param, mediType == StockMediType.Medicine
                    ? MOS.LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonLoaiThuoc
                    : MOS.LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonLoaiVatTu);
                return false;
            }

            if (fromTime.HasValue && toTime.HasValue)
            {
                // 2. FROM_TIME phai <= TO_TIME
                if (fromTime.Value > toTime.Value)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.StockByWarehouse_TuNgayPhaiNhoHonHoacBangDenNgay);
                    return false;
                }

                // 3. Khoang thoi gian khong vuot qua gioi han toi da (5 nam)
                DateTime? from = ToDateTime(fromTime.Value);
                DateTime? to = ToDateTime(toTime.Value);
                if (from.HasValue && to.HasValue && (to.Value - from.Value).TotalDays > MAX_RANGE_DAYS)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.StockByWarehouse_KhoangThoiGianVuotGioiHan);
                    return false;
                }
            }

            return true;
        }

        /// <summary>Danh sach kho dang hoat dong, loc theo mediStockIds neu duoc cung cap.</summary>
        private List<HIS_MEDI_STOCK> GetActiveStocks(List<long> mediStockIds)
        {
            List<HIS_MEDI_STOCK> stocks = DAOWorker.SqlDAO.GetSql<HIS_MEDI_STOCK>(
                "SELECT * FROM HIS_MEDI_STOCK WHERE IS_ACTIVE = 1");
            if (stocks != null && mediStockIds != null && mediStockIds.Count > 0)
            {
                HashSet<long> set = new HashSet<long>(mediStockIds);
                stocks = stocks.Where(o => set.Contains(o.ID)).ToList();
            }
            return stocks;
        }

        /// <summary>Ton hien tai theo kho = SUM(AMOUNT) tren BEAN dang active, GROUP BY kho.</summary>
        private Dictionary<long, decimal> SumBeanByStock(long typeId)
        {
            string sql = "SELECT MEDI_STOCK_ID AS MEDI_STOCK_ID, SUM(AMOUNT) AS QUANTITY FROM " + BeanTable
                + " WHERE IS_ACTIVE = 1 AND MEDI_STOCK_ID IS NOT NULL AND " + BeanTypeColumn + " = :param1"
                + " GROUP BY MEDI_STOCK_ID";
            return ToDict(DAOWorker.SqlDAO.GetSql<StockByWarehouseAggrSDO>(sql, typeId));
        }

        /// <summary>
        /// Tong so luong nhap/xuat da duyet theo kho, GROUP BY kho (1 lan truy van - khong loop tung kho).
        /// geTime: can duoi (>=) cho ky; leTime: can tren (<=) cho ky; gtTime: bien dong SAU moc (>).
        /// </summary>
        private Dictionary<long, decimal> SumByStock(bool isImport, long typeId, long? geTime, long? leTime, long? gtTime)
        {
            string view = isImport ? ImpView : ExpView;
            string timeCol = isImport ? "IMP_TIME" : "EXP_TIME";
            string sttCol = isImport ? "IMP_MEST_STT_ID" : "EXP_MEST_STT_ID";
            // Khop voi engine chot ky: nhap quy theo kho header (MEDI_STOCK_ID),
            // xuat quy theo kho nguon tren detail (TDL_MEDI_STOCK_ID).
            string stockCol = isImport ? "MEDI_STOCK_ID" : "TDL_MEDI_STOCK_ID";
            long sttId = isImport
                ? IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT
                : IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE;

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ").Append(stockCol).Append(" AS MEDI_STOCK_ID, SUM(AMOUNT) AS QUANTITY FROM ").Append(view)
              .Append(" WHERE IS_DELETE = 0 AND ").Append(stockCol).Append(" IS NOT NULL");
            if (!isImport)
            {
                sb.Append(" AND IS_EXPORT = 1");
            }

            ps.Add(typeId);
            sb.Append(" AND ").Append(ViewTypeColumn).Append(" = :param").Append(ps.Count);
            ps.Add(sttId);
            sb.Append(" AND ").Append(sttCol).Append(" = :param").Append(ps.Count);

            if (geTime.HasValue)
            {
                ps.Add(geTime.Value);
                sb.Append(" AND ").Append(timeCol).Append(" >= :param").Append(ps.Count);
            }
            if (leTime.HasValue)
            {
                ps.Add(leTime.Value);
                sb.Append(" AND ").Append(timeCol).Append(" <= :param").Append(ps.Count);
            }
            if (gtTime.HasValue)
            {
                ps.Add(gtTime.Value);
                sb.Append(" AND ").Append(timeCol).Append(" > :param").Append(ps.Count);
            }

            sb.Append(" GROUP BY ").Append(stockCol);
            return ToDict(DAOWorker.SqlDAO.GetSql<StockByWarehouseAggrSDO>(sb.ToString(), ps.ToArray()));
        }

        private static Dictionary<long, decimal> ToDict(List<StockByWarehouseAggrSDO> rows)
        {
            Dictionary<long, decimal> dict = new Dictionary<long, decimal>();
            if (rows != null)
            {
                foreach (var r in rows)
                {
                    dict[r.MEDI_STOCK_ID] = r.QUANTITY;
                }
            }
            return dict;
        }

        private static decimal GetValue(Dictionary<long, decimal> dict, long key)
        {
            decimal v;
            return dict != null && dict.TryGetValue(key, out v) ? v : 0m;
        }

        /// <summary>
        /// Chuyen so thoi gian (yyyyMMddHHmmss hoac yyyyMMdd) sang DateTime.
        /// Uu tien helper chuan cua he thong, fallback parse de tranh bo qua check khi gia tri thieu phan gio.
        /// </summary>
        private static DateTime? ToDateTime(long timeNumber)
        {
            DateTime? dt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(timeNumber);
            if (dt.HasValue)
            {
                return dt;
            }

            string s = timeNumber.ToString();
            if (s.Length == 8) s += "000000"; // chi co yyyyMMdd => bu 00:00:00
            if (s.Length == 14)
            {
                DateTime parsed;
                if (DateTime.TryParseExact(s, "yyyyMMddHHmmss",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out parsed))
                {
                    return parsed;
                }
            }
            return null;
        }
    }
}
