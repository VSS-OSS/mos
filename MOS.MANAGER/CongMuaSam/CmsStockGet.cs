using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Ton kho hien tai (Tai lieu API v0.3 muc 4.6) va nhap - xuat - ton theo ky (muc 4.7).
    /// </summary>
    class CmsStockGet : BusinessBase
    {
        // Phan loai dong nhap/xuat trong ky
        private const long FLAG_OTHER = 0;
        private const long FLAG_MAIN = 1;     // nhap tu NCC / xuat cap phat su dung
        private const long FLAG_TRANSFER = 2; // chuyen kho

        internal CmsStockGet(CommonParam param)
            : base(param)
        {
        }

        // ===================== 4.6 Ton kho hien tai =====================

        internal bool ValidateStock(CmsStockFilter filter, ref string message)
        {
            List<string> codes = CleanCodes(filter != null ? filter.ItemCodes : null);
            if (codes.Count == 0)
            {
                message = "itemCodes bắt buộc";
                return false;
            }
            if (codes.Count > CmsUtil.MAX_ITEM_CODES)
            {
                message = "itemCodes tối đa " + CmsUtil.MAX_ITEM_CODES + " mã";
                return false;
            }
            return true;
        }

        internal List<CmsStockTDO> GetStock(CmsStockFilter filter)
        {
            List<string> codes = CleanCodes(filter.ItemCodes);
            string asOf = CmsUtil.NowIso();
            List<CmsStockTDO> result = new List<CmsStockTDO>();
            foreach (bool isMedicine in new[] { true, false })
            {
                List<CmsItemRaw> items = GetItems(isMedicine, codes, null);
                if (items.Count == 0) continue;
                Dictionary<long, CmsTypeQtyRaw> qty = this.GetOnHand(isMedicine, items.Select(o => o.ID.Value).ToList())
                    .Where(o => o.TYPE_ID.HasValue).ToDictionary(o => o.TYPE_ID.Value);
                foreach (CmsItemRaw i in items)
                {
                    CmsTypeQtyRaw q;
                    qty.TryGetValue(i.ID.Value, out q);
                    result.Add(new CmsStockTDO
                    {
                        ItemCode = i.ITEM_CODE,
                        ItemName = i.ITEM_NAME,
                        Unit = CmsUtil.Clean(i.UNIT_NAME),
                        QuantityOnHand = q != null ? (q.QTY ?? 0m) : 0m,
                        AvailableQuantity = q != null ? (q.QTY2 ?? 0m) : 0m,
                        AsOf = asOf
                    });
                }
            }
            return result.OrderBy(o => o.ItemCode, StringComparer.Ordinal).ToList();
        }

        /// <summary>QTY: tong ton trong kho; QTY2: phan chua bi giu cua lo dang hoat dong.</summary>
        private List<CmsTypeQtyRaw> GetOnHand(bool isMedicine, List<long> typeIds)
        {
            string beanTable = isMedicine ? "HIS_MEDICINE_BEAN" : "HIS_MATERIAL_BEAN";
            string lotTable = isMedicine ? "HIS_MEDICINE" : "HIS_MATERIAL";
            string lotIdCol = isMedicine ? "MEDICINE_ID" : "MATERIAL_ID";
            string typeCol = isMedicine ? "TDL_MEDICINE_TYPE_ID" : "TDL_MATERIAL_TYPE_ID";
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(B.").Append(typeCol).Append(" AS NUMBER(18,0)) AS TYPE_ID, ");
            sb.Append("CAST(SUM(B.AMOUNT) AS NUMBER(30,6)) AS QTY, ");
            sb.Append("CAST(SUM(CASE WHEN B.IS_ACTIVE = 1 AND M.IS_ACTIVE = 1 THEN B.AMOUNT ELSE 0 END) AS NUMBER(30,6)) AS QTY2 ");
            sb.Append("FROM ").Append(beanTable).Append(" B JOIN ").Append(lotTable).Append(" M ON M.ID = B.").Append(lotIdCol).Append(" ");
            sb.Append("WHERE B.MEDI_STOCK_ID IS NOT NULL AND NVL(B.IS_DELETE,0) = 0 AND ").Append(CmsUtil.InLong("B." + typeCol, typeIds));
            sb.Append(" GROUP BY B.").Append(typeCol);
            return DAOWorker.SqlDAO.GetSql<CmsTypeQtyRaw>(sb.ToString()) ?? new List<CmsTypeQtyRaw>();
        }

        // ===================== 4.7 Nhap - xuat - ton theo ky =====================

        private long fromTime;
        private long toTime;
        private long? mediStockId;

        internal bool ValidateMovement(CmsStockMovementFilter filter, ref string message)
        {
            if (filter == null) filter = new CmsStockMovementFilter();
            long f, t; DateTime fd, td;
            if (!CmsUtil.TryParseDate(filter.FromDate, out f, out fd) || !CmsUtil.TryParseDate(filter.ToDate, out t, out td))
            {
                message = "fromDate, toDate bắt buộc, định dạng yyyy-MM-dd";
                return false;
            }
            if (td < fd)
            {
                message = "toDate phải lớn hơn hoặc bằng fromDate";
                return false;
            }
            if ((td - fd).TotalDays + 1 > CmsUtil.MAX_MOVEMENT_DAYS)
            {
                message = "Khoảng fromDate - toDate tối đa một năm";
                return false;
            }
            if (CleanCodes(filter.ItemCodes).Count > CmsUtil.MAX_ITEM_CODES)
            {
                message = "itemCodes tối đa " + CmsUtil.MAX_ITEM_CODES + " mã";
                return false;
            }
            this.fromTime = f;
            this.toTime = CmsUtil.DayEnd(td);
            return true;
        }

        internal List<CmsStockMovementTDO> GetMovement(CmsStockMovementFilter filter)
        {
            List<CmsStockMovementTDO> result = new List<CmsStockMovementTDO>();
            string warehouseCode = CmsUtil.Clean(filter.WarehouseCode);
            if (warehouseCode != null)
            {
                List<object> ps = new List<object>();
                string sql = "SELECT CAST(ID AS NUMBER(18,0)) AS ID FROM HIS_MEDI_STOCK WHERE MEDI_STOCK_CODE = " + CmsUtil.P(ps, warehouseCode);
                List<CmsIdRaw> ids = DAOWorker.SqlDAO.GetSql<CmsIdRaw>(sql, ps.ToArray());
                if (ids == null || ids.Count == 0 || !ids[0].ID.HasValue) return result;
                this.mediStockId = ids[0].ID;
            }
            // Cong moi kho: chuyen kho giua cac kho khong phai nhap/xuat cua benh vien
            bool excludeTransfer = !this.mediStockId.HasValue;
            List<string> codes = CleanCodes(filter.ItemCodes);

            foreach (bool isMedicine in new[] { true, false })
            {
                List<CmsTypeQtyRaw> inPeriod = this.GetImport(isMedicine, null, false);
                List<CmsTypeQtyRaw> outPeriod = this.GetExport(isMedicine, null, false);
                if (excludeTransfer)
                {
                    inPeriod = inPeriod.Where(o => o.FLAG != FLAG_TRANSFER).ToList();
                    outPeriod = outPeriod.Where(o => o.FLAG != FLAG_TRANSFER).ToList();
                }

                List<CmsItemRaw> items;
                if (codes.Count > 0)
                {
                    items = GetItems(isMedicine, codes, null);
                }
                else
                {
                    // Moi mat hang co phat sinh trong ky
                    List<long> moved = inPeriod.Concat(outPeriod).Where(o => o.TYPE_ID.HasValue && (o.QTY ?? 0m) != 0m)
                        .Select(o => o.TYPE_ID.Value).Distinct().ToList();
                    items = moved.Count > 0 ? GetItems(isMedicine, null, moved) : new List<CmsItemRaw>();
                }
                if (items.Count == 0) continue;
                List<long> typeIds = items.Select(o => o.ID.Value).ToList();

                // Ton cuoi ky tung kho = ton hien tai - nhap sau ky + xuat sau ky (tinh ca chuyen kho)
                List<CmsTypeQtyRaw> current = this.GetCurrent(isMedicine, typeIds);
                List<CmsTypeQtyRaw> inAfter = this.GetImport(isMedicine, typeIds, true);
                List<CmsTypeQtyRaw> outAfter = this.GetExport(isMedicine, typeIds, true);
                Dictionary<string, decimal> ending = new Dictionary<string, decimal>();
                Accumulate(ending, current, 1m);
                Accumulate(ending, inAfter, -1m);
                Accumulate(ending, outAfter, 1m);

                Dictionary<string, decimal> stockPrice = this.GetStockPrice(isMedicine, typeIds)
                    .Where(o => o.TYPE_ID.HasValue && o.GROUP_ID.HasValue && o.QTY.HasValue)
                    .ToDictionary(o => Key(o.TYPE_ID.Value, o.GROUP_ID.Value), o => o.QTY.Value);
                Dictionary<long, decimal> lastPrice = this.GetLastPrice(isMedicine, typeIds)
                    .Where(o => o.TYPE_ID.HasValue && o.QTY.HasValue).ToDictionary(o => o.TYPE_ID.Value, o => o.QTY.Value);

                long[] usage = new long[] { FLAG_MAIN };
                foreach (CmsItemRaw i in items)
                {
                    long typeId = i.ID.Value;
                    string prefix = typeId + "_";
                    decimal endQty = 0m;
                    decimal endValue = 0m;
                    bool hasValue = false;
                    foreach (KeyValuePair<string, decimal> e in ending.Where(o => o.Key.StartsWith(prefix)))
                    {
                        endQty += e.Value;
                        if (e.Value == 0m) continue;
                        decimal price;
                        if (!stockPrice.TryGetValue(e.Key, out price) && !lastPrice.TryGetValue(typeId, out price)) continue;
                        endValue += e.Value * price;
                        hasValue = true;
                    }
                    decimal inQty = inPeriod.Where(o => o.TYPE_ID == typeId).Sum(o => o.QTY ?? 0m);
                    decimal outQty = outPeriod.Where(o => o.TYPE_ID == typeId).Sum(o => o.QTY ?? 0m);
                    result.Add(new CmsStockMovementTDO
                    {
                        ItemCode = i.ITEM_CODE,
                        ItemName = i.ITEM_NAME,
                        Unit = CmsUtil.Clean(i.UNIT_NAME),
                        EndingQuantity = endQty,
                        IncomingQuantity = inQty,
                        OutgoingQuantity = outQty,
                        BeginningQuantity = endQty - inQty + outQty,
                        EndingValue = hasValue ? (decimal?)Math.Round(endValue, 6) : (endQty == 0m ? (decimal?)0m : null),
                        IncomingPurchaseQuantity = inPeriod.Where(o => o.TYPE_ID == typeId && o.FLAG == FLAG_MAIN).Sum(o => o.QTY ?? 0m),
                        OutgoingUsageQuantity = outPeriod.Where(o => o.TYPE_ID == typeId && usage.Contains(o.FLAG ?? -1)).Sum(o => o.QTY ?? 0m)
                    });
                }
            }
            return result.OrderBy(o => o.ItemCode, StringComparer.Ordinal).ToList();
        }

        private static string Key(long typeId, long stockId)
        {
            return typeId + "_" + stockId;
        }

        private static void Accumulate(Dictionary<string, decimal> dic, List<CmsTypeQtyRaw> rows, decimal sign)
        {
            foreach (CmsTypeQtyRaw r in rows)
            {
                if (!r.TYPE_ID.HasValue || !r.GROUP_ID.HasValue) continue;
                string k = Key(r.TYPE_ID.Value, r.GROUP_ID.Value);
                decimal v;
                dic.TryGetValue(k, out v);
                dic[k] = v + sign * (r.QTY ?? 0m);
            }
        }

        /// <summary>Ton hien tai theo mat hang, kho.</summary>
        private List<CmsTypeQtyRaw> GetCurrent(bool isMedicine, List<long> typeIds)
        {
            string beanTable = isMedicine ? "HIS_MEDICINE_BEAN" : "HIS_MATERIAL_BEAN";
            string typeCol = isMedicine ? "TDL_MEDICINE_TYPE_ID" : "TDL_MATERIAL_TYPE_ID";
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(B.").Append(typeCol).Append(" AS NUMBER(18,0)) AS TYPE_ID, CAST(B.MEDI_STOCK_ID AS NUMBER(18,0)) AS GROUP_ID, ");
            sb.Append("CAST(SUM(B.AMOUNT) AS NUMBER(30,6)) AS QTY FROM ").Append(beanTable).Append(" B ");
            sb.Append("WHERE B.MEDI_STOCK_ID IS NOT NULL AND NVL(B.IS_DELETE,0) = 0 AND ").Append(CmsUtil.InLong("B." + typeCol, typeIds));
            if (this.mediStockId.HasValue) sb.Append(" AND B.MEDI_STOCK_ID = ").Append(CmsUtil.P(ps, this.mediStockId.Value));
            sb.Append(" GROUP BY B.").Append(typeCol).Append(", B.MEDI_STOCK_ID");
            return DAOWorker.SqlDAO.GetSql<CmsTypeQtyRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsTypeQtyRaw>();
        }

        /// <summary>
        /// Nhap da thuc nhap, nhom theo mat hang, kho, loai (FLAG). after = true: sau ky; false: trong ky.
        /// typeIds null: moi mat hang.
        /// </summary>
        private List<CmsTypeQtyRaw> GetImport(bool isMedicine, List<long> typeIds, bool after)
        {
            string lineTable = isMedicine ? "HIS_IMP_MEST_MEDICINE" : "HIS_IMP_MEST_MATERIAL";
            string lotTable = isMedicine ? "HIS_MEDICINE" : "HIS_MATERIAL";
            string lotIdCol = isMedicine ? "MEDICINE_ID" : "MATERIAL_ID";
            string typeCol = isMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID";
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(M.").Append(typeCol).Append(" AS NUMBER(18,0)) AS TYPE_ID, CAST(H.MEDI_STOCK_ID AS NUMBER(18,0)) AS GROUP_ID, ");
            sb.Append("CAST(CASE WHEN H.CHMS_EXP_MEST_ID IS NOT NULL THEN ").Append(FLAG_TRANSFER)
              .Append(" WHEN H.IMP_MEST_TYPE_ID = ").Append(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC)
              .Append(" THEN ").Append(FLAG_MAIN).Append(" ELSE ").Append(FLAG_OTHER).Append(" END AS NUMBER(18,0)) AS FLAG, ");
            sb.Append("CAST(SUM(L.AMOUNT) AS NUMBER(30,6)) AS QTY ");
            sb.Append("FROM ").Append(lineTable).Append(" L JOIN HIS_IMP_MEST H ON H.ID = L.IMP_MEST_ID ");
            sb.Append("JOIN ").Append(lotTable).Append(" M ON M.ID = L.").Append(lotIdCol).Append(" ");
            sb.Append("WHERE NVL(L.IS_DELETE,0) = 0 AND NVL(H.IS_DELETE,0) = 0 AND H.IMP_MEST_STT_ID = ")
              .Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT));
            if (after)
            {
                sb.Append(" AND H.IMP_TIME > ").Append(CmsUtil.P(ps, this.toTime));
            }
            else
            {
                sb.Append(" AND H.IMP_TIME >= ").Append(CmsUtil.P(ps, this.fromTime));
                sb.Append(" AND H.IMP_TIME <= ").Append(CmsUtil.P(ps, this.toTime));
            }
            if (this.mediStockId.HasValue) sb.Append(" AND H.MEDI_STOCK_ID = ").Append(CmsUtil.P(ps, this.mediStockId.Value));
            if (typeIds != null) sb.Append(" AND ").Append(CmsUtil.InLong("M." + typeCol, typeIds));
            sb.Append(" GROUP BY M.").Append(typeCol).Append(", H.MEDI_STOCK_ID, ");
            sb.Append("CASE WHEN H.CHMS_EXP_MEST_ID IS NOT NULL THEN ").Append(FLAG_TRANSFER)
              .Append(" WHEN H.IMP_MEST_TYPE_ID = ").Append(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC)
              .Append(" THEN ").Append(FLAG_MAIN).Append(" ELSE ").Append(FLAG_OTHER).Append(" END");
            return DAOWorker.SqlDAO.GetSql<CmsTypeQtyRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsTypeQtyRaw>();
        }

        /// <summary>Xuat da thuc xuat, nhom theo mat hang, kho, loai (FLAG). Nhu GetImport.</summary>
        private List<CmsTypeQtyRaw> GetExport(bool isMedicine, List<long> typeIds, bool after)
        {
            string lineTable = isMedicine ? "HIS_EXP_MEST_MEDICINE" : "HIS_EXP_MEST_MATERIAL";
            string typeCol = isMedicine ? "TDL_MEDICINE_TYPE_ID" : "TDL_MATERIAL_TYPE_ID";
            List<long> usageTypes = HisCongMuaSamCFG.USAGE_EXP_MEST_TYPE_IDS;
            string usageCase = usageTypes.Count > 0 ? (" WHEN " + CmsUtil.InLong("H.EXP_MEST_TYPE_ID", usageTypes) + " THEN " + FLAG_MAIN) : "";
            string flagExpr = "CASE WHEN H.IMP_MEDI_STOCK_ID IS NOT NULL THEN " + FLAG_TRANSFER + usageCase + " ELSE " + FLAG_OTHER + " END";

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(L.").Append(typeCol).Append(" AS NUMBER(18,0)) AS TYPE_ID, CAST(L.TDL_MEDI_STOCK_ID AS NUMBER(18,0)) AS GROUP_ID, ");
            sb.Append("CAST(").Append(flagExpr).Append(" AS NUMBER(18,0)) AS FLAG, ");
            sb.Append("CAST(SUM(L.AMOUNT) AS NUMBER(30,6)) AS QTY ");
            sb.Append("FROM ").Append(lineTable).Append(" L JOIN HIS_EXP_MEST H ON H.ID = L.EXP_MEST_ID ");
            sb.Append("WHERE L.IS_EXPORT = 1 AND NVL(L.IS_DELETE,0) = 0");
            if (after)
            {
                sb.Append(" AND L.EXP_TIME > ").Append(CmsUtil.P(ps, this.toTime));
            }
            else
            {
                sb.Append(" AND L.EXP_TIME >= ").Append(CmsUtil.P(ps, this.fromTime));
                sb.Append(" AND L.EXP_TIME <= ").Append(CmsUtil.P(ps, this.toTime));
            }
            if (this.mediStockId.HasValue) sb.Append(" AND L.TDL_MEDI_STOCK_ID = ").Append(CmsUtil.P(ps, this.mediStockId.Value));
            if (typeIds != null) sb.Append(" AND ").Append(CmsUtil.InLong("L." + typeCol, typeIds));
            sb.Append(" GROUP BY L.").Append(typeCol).Append(", L.TDL_MEDI_STOCK_ID, ").Append(flagExpr);
            return DAOWorker.SqlDAO.GetSql<CmsTypeQtyRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsTypeQtyRaw>();
        }

        /// <summary>Gia nhap cua lo nhap gan nhat con ton, theo mat hang, kho (QTY = gia).</summary>
        private List<CmsTypeQtyRaw> GetStockPrice(bool isMedicine, List<long> typeIds)
        {
            string beanTable = isMedicine ? "HIS_MEDICINE_BEAN" : "HIS_MATERIAL_BEAN";
            string lotTable = isMedicine ? "HIS_MEDICINE" : "HIS_MATERIAL";
            string lotIdCol = isMedicine ? "MEDICINE_ID" : "MATERIAL_ID";
            string typeCol = isMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID";
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(M.").Append(typeCol).Append(" AS NUMBER(18,0)) AS TYPE_ID, CAST(B.MEDI_STOCK_ID AS NUMBER(18,0)) AS GROUP_ID, ");
            sb.Append("CAST(MAX(M.IMP_PRICE) KEEP (DENSE_RANK LAST ORDER BY M.IMP_TIME NULLS FIRST, M.ID) AS NUMBER(30,6)) AS QTY ");
            sb.Append("FROM ").Append(beanTable).Append(" B JOIN ").Append(lotTable).Append(" M ON M.ID = B.").Append(lotIdCol).Append(" ");
            sb.Append("WHERE B.MEDI_STOCK_ID IS NOT NULL AND NVL(B.IS_DELETE,0) = 0 AND B.AMOUNT > 0 AND ").Append(CmsUtil.InLong("M." + typeCol, typeIds));
            if (this.mediStockId.HasValue) sb.Append(" AND B.MEDI_STOCK_ID = ").Append(CmsUtil.P(ps, this.mediStockId.Value));
            sb.Append(" GROUP BY M.").Append(typeCol).Append(", B.MEDI_STOCK_ID");
            return DAOWorker.SqlDAO.GetSql<CmsTypeQtyRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsTypeQtyRaw>();
        }

        /// <summary>Kho da het hang luc truy van: dung gia nhap cua lo nhap gan nhat cua mat hang (QTY = gia).</summary>
        private List<CmsTypeQtyRaw> GetLastPrice(bool isMedicine, List<long> typeIds)
        {
            string lotTable = isMedicine ? "HIS_MEDICINE" : "HIS_MATERIAL";
            string typeCol = isMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID";
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(M.").Append(typeCol).Append(" AS NUMBER(18,0)) AS TYPE_ID, ");
            sb.Append("CAST(MAX(M.IMP_PRICE) KEEP (DENSE_RANK LAST ORDER BY M.IMP_TIME NULLS FIRST, M.ID) AS NUMBER(30,6)) AS QTY ");
            sb.Append("FROM ").Append(lotTable).Append(" M WHERE NVL(M.IS_DELETE,0) = 0 AND M.IMP_TIME IS NOT NULL AND ").Append(CmsUtil.InLong("M." + typeCol, typeIds));
            sb.Append(" GROUP BY M.").Append(typeCol);
            return DAOWorker.SqlDAO.GetSql<CmsTypeQtyRaw>(sb.ToString()) ?? new List<CmsTypeQtyRaw>();
        }

        // ===================== Dung chung =====================

        private static List<string> CleanCodes(List<string> codes)
        {
            return codes != null ? codes.Select(CmsUtil.Clean).Where(o => o != null).Distinct().ToList() : new List<string>();
        }

        /// <summary>Mat hang (la) theo ma hoac theo ID. Don vi la don vi co so (nhu 4.3).</summary>
        internal static List<CmsItemRaw> GetItems(bool isMedicine, List<string> codes, List<long> ids)
        {
            string table = isMedicine ? "HIS_MEDICINE_TYPE" : "HIS_MATERIAL_TYPE";
            string codeCol = isMedicine ? "MEDICINE_TYPE_CODE" : "MATERIAL_TYPE_CODE";
            string nameCol = isMedicine ? "MEDICINE_TYPE_NAME" : "MATERIAL_TYPE_NAME";
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT '").Append(isMedicine ? CmsUtil.ITEM_KIND_MEDICINE : CmsUtil.ITEM_KIND_MATERIAL).Append("' AS KIND, ");
            sb.Append("CAST(T.ID AS NUMBER(18,0)) AS ID, T.").Append(codeCol).Append(" AS ITEM_CODE, T.").Append(nameCol).Append(" AS ITEM_NAME, ");
            sb.Append("U.SERVICE_UNIT_NAME AS UNIT_NAME, CAST(NULL AS NUMBER(30,6)) AS CATALOG_PRICE ");
            sb.Append("FROM ").Append(table).Append(" T LEFT JOIN HIS_SERVICE_UNIT U ON U.ID = T.TDL_SERVICE_UNIT_ID ");
            sb.Append("WHERE NVL(T.IS_DELETE,0) = 0 AND NVL(T.IS_LEAF,0) = 1");
            if (codes != null) sb.Append(" AND ").Append(CmsUtil.InStr(ps, "T." + codeCol, codes));
            if (ids != null) sb.Append(" AND ").Append(CmsUtil.InLong("T.ID", ids));
            List<CmsItemRaw> rows = DAOWorker.SqlDAO.GetSql<CmsItemRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsItemRaw>();
            return rows.Where(o => o.ID.HasValue).ToList();
        }
    }
}
