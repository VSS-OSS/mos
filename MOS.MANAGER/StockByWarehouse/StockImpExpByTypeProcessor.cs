using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.StockByWarehouse
{
    /// <summary>
    /// Service dung chung tinh ton kho nhap/xuat/ton cuoi ky theo grain (kho x loai) cho
    /// nhieu loai thuoc/vat tu tai cac kho da chon - tham so hoa theo loai de tranh duplicate.
    ///
    /// Cach tinh (neo theo ton hien tai BEAN):
    ///   - AMOUNT       = TON THUC = SUM(AMOUNT) BEAN con nam trong kho (IS_DELETE = 0, MEDI_STOCK_ID IN kho),
    ///                    KE CA bean dang giu cho phieu xuat (IS_ACTIVE = 0 nhung chua thuc xuat) va lo khoa
    ///                    - khop cot "So luong ton" cua cay ton (khong phai kha dung).
    ///   - CLOSE        = ton thuc - nhap-sau-TO + xuat-sau-TO (ton VAT LY tai TO_TIME: nhanh quy nguoc tinh
    ///                    DU moi loai phieu ke ca chuyen kho; xuat tinh theo IS_EXPORT = 1 bat ke trang thai
    ///                    header vi bean roi kho tai thoi diem thuc xuat). Khong co TO_TIME => CLOSE = ton thuc.
    ///   - TOTAL_IMP/EXP= tong nhap/xuat da hoan thanh trong [FROM_TIME, TO_TIME]; KHONG tinh phieu
    ///                    CHUYEN KHO (IMP/EXP_MEST_TYPE ID__CK). Khong co FROM_TIME => 0.
    ///   - IMP_PRICE    = gia lo nhap gan nhat con ton (theo IMP_TIME); fallback gia danh muc.
    ///
    /// Danh sach goc NEO theo ton thuc te trong BEAN (khong neo theo cau hinh kho-loai) - tra ve
    /// tat ca cap (kho x loai) dang con ton thuoc cac kho da chon.
    /// </summary>
    public class StockImpExpByTypeProcessor : BusinessBase
    {
        private readonly StockMediType mediType;

        public StockImpExpByTypeProcessor(CommonParam param, StockMediType mediType)
            : base(param)
        {
            this.mediType = mediType;
        }

        private bool IsMedicine { get { return mediType == StockMediType.Medicine; } }

        // Cau hinh bang / cot theo loai (thuoc / vat tu)
        private string StockTypeView { get { return IsMedicine ? "V_HIS_MEDI_STOCK_METY" : "V_HIS_MEDI_STOCK_MATY"; } }
        private string StockTypeIdCol { get { return IsMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID"; } }
        private string TypeView { get { return IsMedicine ? "V_HIS_MEDICINE_TYPE" : "V_HIS_MATERIAL_TYPE"; } }
        private string TypeCodeCol { get { return IsMedicine ? "MEDICINE_TYPE_CODE" : "MATERIAL_TYPE_CODE"; } }
        private string TypeNameCol { get { return IsMedicine ? "MEDICINE_TYPE_NAME" : "MATERIAL_TYPE_NAME"; } }

        private string BeanTable { get { return IsMedicine ? "HIS_MEDICINE_BEAN" : "HIS_MATERIAL_BEAN"; } }
        private string BeanTypeCol { get { return IsMedicine ? "TDL_MEDICINE_TYPE_ID" : "TDL_MATERIAL_TYPE_ID"; } }
        private string BeanImpPriceCol { get { return IsMedicine ? "TDL_MEDICINE_IMP_PRICE" : "TDL_MATERIAL_IMP_PRICE"; } }
        private string BeanImpTimeCol { get { return IsMedicine ? "TDL_MEDICINE_IMP_TIME" : "TDL_MATERIAL_IMP_TIME"; } }

        private string ImpView { get { return IsMedicine ? "V_HIS_IMP_MEST_MEDICINE" : "V_HIS_IMP_MEST_MATERIAL"; } }
        private string ExpView { get { return IsMedicine ? "V_HIS_EXP_MEST_MEDICINE" : "V_HIS_EXP_MEST_MATERIAL"; } }
        private string ViewTypeCol { get { return IsMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID"; } }

        public List<StockImpExpRowSDO> Process(List<long> mediStockIds, long? fromTime, long? toTime, string typeCode, string typeName, short? isActive)
        {
            // 1. Validate
            if (!Validate(mediStockIds, fromTime, toTime))
            {
                return null;
            }

            string inStocks = "(" + string.Join(",", mediStockIds.Distinct()) + ")";

            // 2. Danh sach goc: cau hinh kho x loai (join view loai de lay mo ta)
            List<StockImpExpBaseRowSDO> baseRows = GetBaseRows(inStocks, typeCode, typeName, isActive);
            if (baseRows == null || baseRows.Count == 0)
            {
                return new List<StockImpExpRowSDO>();
            }

            // 3. Ton hien tai + gia lo gan nhat tu BEAN, gom theo (kho, loai)
            Dictionary<string, decimal> currentByKey = new Dictionary<string, decimal>();
            Dictionary<string, decimal> impPriceByKey = new Dictionary<string, decimal>();
            LoadBean(inStocks, currentByKey, impPriceByKey);

            // 4. Bien dong da hoan thanh SAU TO_TIME (de quy nguoc ve ton cuoi ky)
            Dictionary<string, decimal> inAfterTo = new Dictionary<string, decimal>();
            Dictionary<string, decimal> outAfterTo = new Dictionary<string, decimal>();
            if (toTime.HasValue)
            {
                inAfterTo = SumByStockType(true, inStocks, null, null, toTime);
                outAfterTo = SumByStockType(false, inStocks, null, null, toTime);
            }

            // 5. Nhap / xuat da hoan thanh trong ky [FROM_TIME, TO_TIME] (chi khi co FROM_TIME)
            Dictionary<string, decimal> inInPeriod = new Dictionary<string, decimal>();
            Dictionary<string, decimal> outInPeriod = new Dictionary<string, decimal>();
            if (fromTime.HasValue)
            {
                inInPeriod = SumByStockType(true, inStocks, fromTime, toTime, null);
                outInPeriod = SumByStockType(false, inStocks, fromTime, toTime, null);
            }

            // 6. Dung tung dong ket qua
            List<StockImpExpRowSDO> result = new List<StockImpExpRowSDO>();
            foreach (var b in baseRows)
            {
                string key = Key(b.MEDI_STOCK_ID, b.TYPE_ID);
                decimal current = GetValue(currentByKey, key);
                decimal closeQty = toTime.HasValue
                    ? current - GetValue(inAfterTo, key) + GetValue(outAfterTo, key)
                    : current;

                decimal impPrice;
                if (!impPriceByKey.TryGetValue(key, out impPrice))
                {
                    impPrice = b.CATALOG_IMP_PRICE ?? 0m;
                }

                result.Add(new StockImpExpRowSDO
                {
                    MEDI_STOCK_ID = b.MEDI_STOCK_ID,
                    MEDI_STOCK_CODE = b.MEDI_STOCK_CODE,
                    MEDI_STOCK_NAME = b.MEDI_STOCK_NAME,
                    TYPE_ID = b.TYPE_ID,
                    TYPE_CODE = b.TYPE_CODE,
                    TYPE_NAME = b.TYPE_NAME,
                    ACTIVE_INGR_BHYT_NAME = b.ACTIVE_INGR_BHYT_NAME,
                    CONCENTRA = b.CONCENTRA,
                    PACKING_TYPE_NAME = b.PACKING_TYPE_NAME,
                    USE_FORM_NAME = b.USE_FORM_NAME,
                    UNIT_NAME = b.UNIT_NAME,
                    IMP_PRICE = impPrice,
                    AMOUNT = current,
                    TOTAL_IMP_QUANTITY = GetValue(inInPeriod, key),
                    TOTAL_EXP_QUANTITY = GetValue(outInPeriod, key),
                    CLOSE_QUANTITY = closeQty
                });
            }

            return result
                .OrderBy(o => o.MEDI_STOCK_NAME)
                .ThenBy(o => o.TYPE_NAME)
                .ToList();
        }

        private bool Validate(List<long> mediStockIds, long? fromTime, long? toTime)
        {
            // 1. Toi thieu 1 kho
            if (mediStockIds == null || mediStockIds.Count == 0)
            {
                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonKho);
                return false;
            }

            // 2. FROM_TIME phai <= TO_TIME (khi ca hai co gia tri)
            if (fromTime.HasValue && toTime.HasValue && fromTime.Value > toTime.Value)
            {
                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.StockByWarehouse_TuNgayPhaiNhoHonHoacBangDenNgay);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Danh sach (kho x loai) lam khung ket qua. NEO theo TON THUC TE trong BEAN (khong neo theo
        /// V_HIS_MEDI_STOCK_METY/MATY): cau hinh kho-loai thuong thieu nhieu loai dang con ton => neo theo
        /// cau hinh se lam bao cao mat dong (FE liet ke thuoc theo BEAN nen 2 ben phai khop).
        /// Lay distinct (kho, loai) tu BEAN, join V_HIS_MEDI_STOCK lay ma/ten kho, LEFT JOIN view loai lay mo ta.
        /// </summary>
        private List<StockImpExpBaseRowSDO> GetBaseRows(string inStocks, string typeCode, string typeName, short? isActive)
        {
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT st.ID AS MEDI_STOCK_ID, st.MEDI_STOCK_CODE AS MEDI_STOCK_CODE, st.MEDI_STOCK_NAME AS MEDI_STOCK_NAME, ");
            sb.Append("b.TYPE_ID AS TYPE_ID, ");
            sb.Append("t.").Append(TypeCodeCol).Append(" AS TYPE_CODE, ");
            sb.Append("t.").Append(TypeNameCol).Append(" AS TYPE_NAME, ");
            if (IsMedicine)
            {
                sb.Append("t.ACTIVE_INGR_BHYT_NAME AS ACTIVE_INGR_BHYT_NAME, ");
                sb.Append("t.MEDICINE_USE_FORM_NAME AS USE_FORM_NAME, ");
            }
            else
            {
                sb.Append("CAST(NULL AS NVARCHAR2(1)) AS ACTIVE_INGR_BHYT_NAME, ");
                sb.Append("CAST(NULL AS NVARCHAR2(1)) AS USE_FORM_NAME, ");
            }
            sb.Append("t.CONCENTRA AS CONCENTRA, ");
            sb.Append("t.PACKING_TYPE_NAME AS PACKING_TYPE_NAME, ");
            sb.Append("t.SERVICE_UNIT_NAME AS UNIT_NAME, ");
            sb.Append("t.IMP_PRICE AS CATALOG_IMP_PRICE ");
            // TON THUC: bean con nam trong kho (IS_DELETE = 0) - KHONG loc IS_ACTIVE vi bean giu cho
            // phieu xuat bi set IS_ACTIVE = 0 nhung van thuoc ton kho (chi roi kho khi thuc xuat).
            sb.Append("FROM (SELECT DISTINCT MEDI_STOCK_ID AS MEDI_STOCK_ID, ").Append(BeanTypeCol).Append(" AS TYPE_ID FROM ").Append(BeanTable)
              .Append(" WHERE IS_DELETE = 0 AND ").Append(BeanTypeCol).Append(" IS NOT NULL AND MEDI_STOCK_ID IN ").Append(inStocks).Append(") b ");
            sb.Append("JOIN V_HIS_MEDI_STOCK st ON st.ID = b.MEDI_STOCK_ID ");
            sb.Append("LEFT JOIN ").Append(TypeView).Append(" t ON t.ID = b.TYPE_ID ");
            sb.Append("WHERE 1 = 1");

            // isActive: khong ap dung o muc bean - AMOUNT la ton thuc (gom ca bean giu cho IS_ACTIVE = 0);
            // khong loc theo cau hinh kho-loai.
            if (!string.IsNullOrEmpty(typeCode))
            {
                ps.Add("%" + typeCode.Trim().ToUpper() + "%");
                sb.Append(" AND UPPER(t.").Append(TypeCodeCol).Append(") LIKE :param").Append(ps.Count);
            }
            if (!string.IsNullOrEmpty(typeName))
            {
                ps.Add("%" + typeName.Trim().ToUpper() + "%");
                sb.Append(" AND UPPER(t.").Append(TypeNameCol).Append(") LIKE :param").Append(ps.Count);
            }

            return DAOWorker.SqlDAO.GetSql<StockImpExpBaseRowSDO>(sb.ToString(), ps.ToArray());
        }

        /// <summary>
        /// Nap TON THUC (SUM) va gia lo nhap gan nhat tu BEAN, gom theo (kho, loai).
        /// KHONG loc IS_ACTIVE: bean giu cho phieu xuat (IS_ACTIVE = 0) van con nam trong kho.
        /// </summary>
        private void LoadBean(string inStocks, Dictionary<string, decimal> currentByKey, Dictionary<string, decimal> impPriceByKey)
        {
            string sql = "SELECT MEDI_STOCK_ID AS MEDI_STOCK_ID, " + BeanTypeCol + " AS TYPE_ID, AMOUNT AS AMOUNT, "
                + BeanImpPriceCol + " AS IMP_PRICE, " + BeanImpTimeCol + " AS IMP_TIME FROM " + BeanTable
                + " WHERE IS_DELETE = 0 AND MEDI_STOCK_ID IN " + inStocks;
            List<StockTypeBeanSDO> rows = DAOWorker.SqlDAO.GetSql<StockTypeBeanSDO>(sql);
            if (rows == null)
            {
                return;
            }

            Dictionary<string, long> latestTimeByKey = new Dictionary<string, long>();
            foreach (var r in rows)
            {
                string key = Key(r.MEDI_STOCK_ID, r.TYPE_ID);

                // ton hien tai: cong don
                decimal cur;
                currentByKey[key] = (currentByKey.TryGetValue(key, out cur) ? cur : 0m) + r.AMOUNT;

                // gia: lay theo lo co IMP_TIME lon nhat
                long t = r.IMP_TIME ?? 0L;
                long prev;
                bool seen = latestTimeByKey.TryGetValue(key, out prev);
                if (!seen || t >= prev)
                {
                    latestTimeByKey[key] = t;
                    impPriceByKey[key] = r.IMP_PRICE ?? 0m;
                }
            }
        }

        /// <summary>
        /// Tong so luong nhap/xuat, GROUP BY (kho, loai) - 1 lan truy van.
        /// geTime: can duoi (>=) cho ky; leTime: can tren (<=) cho ky; gtTime: bien dong SAU moc (>).
        /// 2 nhanh dieu kien khac nhau:
        ///   - TRONG KY (gtTime = null - hien thi Tong nhap/Tong xuat): chi phieu HOAN THANH
        ///     (nhap STT = IMPORT; xuat STT = DONE va IS_EXPORT = 1) va KHONG tinh phieu chuyen kho (ID__CK).
        ///   - SAU TO (gtTime co gia tri - quy nguoc ton cuoi ky = ton VAT LY): tinh DU moi loai phieu
        ///     (ke ca chuyen kho); xuat theo IS_EXPORT = 1 bat ke trang thai header (bean roi kho tai
        ///     thoi diem thuc xuat, phieu co the chua Hoan thanh); nhap theo STT = IMPORT (thuc nhap).
        /// </summary>
        private Dictionary<string, decimal> SumByStockType(bool isImport, string inStocks, long? geTime, long? leTime, long? gtTime)
        {
            string view = isImport ? ImpView : ExpView;
            string timeCol = isImport ? "IMP_TIME" : "EXP_TIME";
            string sttCol = isImport ? "IMP_MEST_STT_ID" : "EXP_MEST_STT_ID";
            // Nhap quy theo kho header (MEDI_STOCK_ID), xuat quy theo kho nguon tren detail (TDL_MEDI_STOCK_ID).
            string stockCol = isImport ? "MEDI_STOCK_ID" : "TDL_MEDI_STOCK_ID";
            bool isPeriod = !gtTime.HasValue;

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ").Append(stockCol).Append(" AS MEDI_STOCK_ID, ").Append(ViewTypeCol).Append(" AS TYPE_ID, SUM(AMOUNT) AS QUANTITY FROM ").Append(view)
              .Append(" WHERE IS_DELETE = 0 AND ").Append(stockCol).Append(" IN ").Append(inStocks)
              .Append(" AND ").Append(ViewTypeCol).Append(" IS NOT NULL");
            if (!isImport)
            {
                // Xuat: luon theo dong da THUC XUAT (bean roi kho tai thoi diem nay)
                sb.Append(" AND IS_EXPORT = 1");
            }

            if (isImport)
            {
                // Nhap: bean vao kho khi phieu sang trang thai da nhap (ca 2 nhanh)
                ps.Add(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT);
                sb.Append(" AND ").Append(sttCol).Append(" = :param").Append(ps.Count);
            }
            else if (isPeriod)
            {
                // Tong xuat trong ky: chi phieu HOAN THANH (nghiep vu Q3/vCong 42961).
                // Nhanh sau-TO KHONG rang buoc STT: phieu da thuc xuat nhung chua Hoan thanh
                // van phai duoc cong nguoc, neu khong ton cuoi ky se sai.
                ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE);
                sb.Append(" AND ").Append(sttCol).Append(" = :param").Append(ps.Count);
            }

            if (isPeriod)
            {
                // Tong nhap/xuat KHONG tinh phieu CHUYEN KHO (chot nghiep vu 2026-07-18).
                // Nhanh sau-TO van tinh chuyen kho vi hang thuc su di chuyen giua kho (ton vat ly).
                ps.Add(isImport
                    ? IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__CK
                    : IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__CK);
                sb.Append(" AND ").Append(isImport ? "IMP_MEST_TYPE_ID" : "EXP_MEST_TYPE_ID")
                  .Append(" <> :param").Append(ps.Count);
            }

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

            sb.Append(" GROUP BY ").Append(stockCol).Append(", ").Append(ViewTypeCol);
            return ToDict(DAOWorker.SqlDAO.GetSql<StockTypeAggrSDO>(sb.ToString(), ps.ToArray()));
        }

        private static string Key(long mediStockId, long typeId)
        {
            return mediStockId + "_" + typeId;
        }

        private static Dictionary<string, decimal> ToDict(List<StockTypeAggrSDO> rows)
        {
            Dictionary<string, decimal> dict = new Dictionary<string, decimal>();
            if (rows != null)
            {
                foreach (var r in rows)
                {
                    dict[Key(r.MEDI_STOCK_ID, r.TYPE_ID)] = r.QUANTITY;
                }
            }
            return dict;
        }

        private static decimal GetValue(Dictionary<string, decimal> dict, string key)
        {
            decimal v;
            return dict != null && dict.TryGetValue(key, out v) ? v : 0m;
        }
    }
}
