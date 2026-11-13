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
    /// <summary>Loai vat tu du tru: Thuoc (Medicine) hoac Vat tu (Material). Chon nguon du lieu cua service chung.</summary>
    public enum AnticipateItemKind
    {
        Medicine,
        Material
    }

    /// <summary>
    /// Tong hop so lieu du tru - dung chung cho THUOC (POST /api/HisMediStockMety/GetForAnticipate)
    /// va VAT TU (POST /api/HisMediStockMaty/GetForAnticipate). Nguon du lieu duoc tham so hoa theo
    /// <see cref="AnticipateItemKind"/> (bang/view + ten cot) de tranh nhan doi logic.
    ///
    /// Gop TOAN VIEN theo tung loai tren pham vi cac kho da chon:
    ///   - So lieu thau (con hieu luc): SL thau / da nhap / con lai / gia sau VAT
    ///   - Ton dau (tai FROM_TIME) = ton hien tai BEAN quy nguoc cac bien dong VAT LY tu FROM_TIME den nay
    ///   - Nhap moi tu NCC (loai nhap tu nha cung cap) da hoan thanh trong ky
    ///   - So su dung = tong xuat da hoan thanh trong ky, loai tru xuat chuyen kho (CK) + hao phi khoa phong (HPKP)
    ///   - Ton cuoi = Ton dau + Nhap moi - So su dung   (cong thuc du tru, khong phai ton vat ly tai TO_TIME)
    ///   - Xuat nhieu nhat: tach So su dung theo tung thang duong lich, lay thang co SL cao nhat
    /// Toan bo tinh bang GROUP BY theo loai (SUM) - khong loop tung dong goi lai DB. Chi id kho duoc
    /// noi truc tiep vao IN (...) (pham vi kho thuong nho); danh sach loai KHONG bao gio bi noi vao IN
    /// (tranh gioi han 1000 phan tu cua Oracle). Ket qua tra ve la dong trung gian <see cref="MediAnticipateSummaryRowSDO"/>,
    /// manager tung loai anh xa sang SDO rieng (MEDICINE_TYPE_* / MATERIAL_TYPE_*).
    /// </summary>
    public class MediAnticipateSummaryProcessor : BusinessBase
    {
        private enum MovementMode
        {
            /// <summary>Bien dong vat ly (quy nguoc ton dau): nhap thuc (STT=IMPORT) / xuat thuc (IS_EXPORT=1), MOI loai phieu ke ca chuyen kho.</summary>
            Physical,
            /// <summary>Nhap moi tu NCC: STT=IMPORT va loai phieu = NCC.</summary>
            SupplierImport,
            /// <summary>So su dung: STT=DONE, IS_EXPORT=1, loai phieu KHAC chuyen kho va hao phi khoa phong.</summary>
            UsageExport
        }

        /// <summary>Mo ta nguon du lieu (bang/view + ten cot) cua mot loai du tru.</summary>
        private sealed class Source
        {
            /// <summary>View danh muc loai (V_HIS_MEDICINE_TYPE / V_HIS_MATERIAL_TYPE).</summary>
            public string TypeView;
            /// <summary>Cot ma loai tren view danh muc VA view thau (MEDICINE_TYPE_CODE / MATERIAL_TYPE_CODE).</summary>
            public string TypeCodeCol;
            /// <summary>Cot ten loai tren view danh muc VA view thau (MEDICINE_TYPE_NAME / MATERIAL_TYPE_NAME).</summary>
            public string TypeNameCol;
            /// <summary>Cot id loai tren view nhap/xuat/thau (MEDICINE_TYPE_ID / MATERIAL_TYPE_ID).</summary>
            public string ViewTypeIdCol;
            /// <summary>Bang ton BEAN (HIS_MEDICINE_BEAN / HIS_MATERIAL_BEAN).</summary>
            public string BeanTable;
            /// <summary>Cot id loai tren bang BEAN (TDL_MEDICINE_TYPE_ID / TDL_MATERIAL_TYPE_ID).</summary>
            public string BeanTypeIdCol;
            /// <summary>View nhap (V_HIS_IMP_MEST_MEDICINE / V_HIS_IMP_MEST_MATERIAL).</summary>
            public string ImpView;
            /// <summary>View xuat (V_HIS_EXP_MEST_MEDICINE / V_HIS_EXP_MEST_MATERIAL).</summary>
            public string ExpView;
            /// <summary>View thau (V_HIS_BID_MEDICINE_TYPE / V_HIS_BID_MATERIAL_TYPE).</summary>
            public string BidView;
            /// <summary>Co "hoat chat BHYT" (chi Thuoc). Vat tu khong co cot nay.</summary>
            public bool HasActiveIngr;
            /// <summary>Ten cot hoat chat BHYT tren view danh muc (chi Thuoc).</summary>
            public string ActiveIngrCol;
            /// <summary>Co "duong dung" (chi Thuoc). Vat tu khong co cot nay.</summary>
            public bool HasUseForm;
            /// <summary>Ten cot duong dung tren view danh muc (chi Thuoc).</summary>
            public string UseFormCol;

            public static Source Of(AnticipateItemKind kind)
            {
                switch (kind)
                {
                    case AnticipateItemKind.Material:
                        return new Source
                        {
                            TypeView = "V_HIS_MATERIAL_TYPE",
                            TypeCodeCol = "MATERIAL_TYPE_CODE",
                            TypeNameCol = "MATERIAL_TYPE_NAME",
                            ViewTypeIdCol = "MATERIAL_TYPE_ID",
                            BeanTable = "HIS_MATERIAL_BEAN",
                            BeanTypeIdCol = "TDL_MATERIAL_TYPE_ID",
                            ImpView = "V_HIS_IMP_MEST_MATERIAL",
                            ExpView = "V_HIS_EXP_MEST_MATERIAL",
                            BidView = "V_HIS_BID_MATERIAL_TYPE",
                            HasActiveIngr = false, // vat tu khong co hoat chat BHYT
                            HasUseForm = false     // vat tu khong co duong dung
                        };
                    case AnticipateItemKind.Medicine:
                    default:
                        return new Source
                        {
                            TypeView = "V_HIS_MEDICINE_TYPE",
                            TypeCodeCol = "MEDICINE_TYPE_CODE",
                            TypeNameCol = "MEDICINE_TYPE_NAME",
                            ViewTypeIdCol = "MEDICINE_TYPE_ID",
                            BeanTable = "HIS_MEDICINE_BEAN",
                            BeanTypeIdCol = "TDL_MEDICINE_TYPE_ID",
                            ImpView = "V_HIS_IMP_MEST_MEDICINE",
                            ExpView = "V_HIS_EXP_MEST_MEDICINE",
                            BidView = "V_HIS_BID_MEDICINE_TYPE",
                            HasActiveIngr = true,
                            ActiveIngrCol = "ACTIVE_INGR_BHYT_NAME",
                            HasUseForm = true,
                            UseFormCol = "MEDICINE_USE_FORM_NAME"
                        };
                }
            }
        }

        public MediAnticipateSummaryProcessor(CommonParam param)
            : base(param)
        {
        }

        public List<MediAnticipateSummaryRowSDO> Process(
            AnticipateItemKind kind, List<long> mediStockIds, long fromTime, long toTime, string typeCode, string typeName, short? isActive)
        {
            // 1. Validate
            if (!Validate(mediStockIds, fromTime, toTime))
            {
                return null;
            }

            Source src = Source.Of(kind);
            string inStocks = "(" + string.Join(",", mediStockIds.Distinct()) + ")";

            // 2. Danh sach goc: loai CON TON hoac CO PHAT SINH (nhap NCC / su dung) trong ky, tren cac kho da chon.
            //    Khung neo bang subquery UNION (khong noi danh sach loai vao IN).
            List<MediAnticipateBaseRowSDO> baseRows = GetBaseRows(src, inStocks, fromTime, toTime, typeCode, typeName, isActive);
            if (baseRows == null || baseRows.Count == 0)
            {
                return new List<MediAnticipateSummaryRowSDO>();
            }

            // 3. Ton hien tai (BEAN) gom theo loai - "ton thuc" (IS_DELETE = 0, khong loc IS_ACTIVE).
            Dictionary<long, decimal> currentByType = SumBeanByType(src, inStocks);

            // 4. Bien dong VAT LY tu FROM_TIME den nay (>= FROM_TIME) de quy nguoc ra ton dau ky.
            Dictionary<long, decimal> physImpFromFrom = SumMovementByType(src, true, inStocks, fromTime, null, MovementMode.Physical);
            Dictionary<long, decimal> physExpFromFrom = SumMovementByType(src, false, inStocks, fromTime, null, MovementMode.Physical);

            // 5. Nhap moi tu NCC trong ky.
            Dictionary<long, decimal> newImportByType = SumMovementByType(src, true, inStocks, fromTime, toTime, MovementMode.SupplierImport);

            // 6. So su dung theo (loai, thang) -> tong su dung + thang xuat cao nhat (1 truy van dung cho ca 2 chi tieu).
            Dictionary<long, decimal> usedByType;
            Dictionary<long, MonthMax> maxExportByType;
            LoadUsage(src, inStocks, fromTime, toTime, out usedByType, out maxExportByType);

            // 7. So lieu thau con hieu luc, gom theo loai.
            Dictionary<long, BidAgg> bidByType = LoadBid(src, typeCode, typeName);

            // 8. Dung tung dong ket qua.
            List<MediAnticipateSummaryRowSDO> result = new List<MediAnticipateSummaryRowSDO>();
            foreach (var b in baseRows)
            {
                decimal open = GetValue(currentByType, b.TYPE_ID)
                             - GetValue(physImpFromFrom, b.TYPE_ID)
                             + GetValue(physExpFromFrom, b.TYPE_ID);
                decimal newImport = GetValue(newImportByType, b.TYPE_ID);
                decimal used = GetValue(usedByType, b.TYPE_ID);

                var row = new MediAnticipateSummaryRowSDO
                {
                    TYPE_ID = b.TYPE_ID,
                    TYPE_CODE = b.TYPE_CODE,
                    TYPE_NAME = b.TYPE_NAME,
                    ACTIVE_INGR_BHYT_NAME = b.ACTIVE_INGR_BHYT_NAME,
                    CONCENTRA = b.CONCENTRA,
                    UNIT_NAME = b.UNIT_NAME,
                    USE_FORM_NAME = b.USE_FORM_NAME,
                    MANUFACTURER_NAME = b.MANUFACTURER_NAME,
                    PRODUCER_NAME = null, // Schema hien khong co truong "nha san xuat" rieng - chi co hang SX (MANUFACTURER).
                    OPEN_QUANTITY = open,
                    NEW_IMPORT_QUANTITY = newImport,
                    USED_QUANTITY = used,
                    CLOSE_QUANTITY = open + newImport - used
                };

                MonthMax mm;
                if (maxExportByType.TryGetValue(b.TYPE_ID, out mm))
                {
                    row.MAX_EXPORT_QUANTITY = mm.Quantity;
                    row.MAX_EXPORT_MONTH = mm.Month;
                }

                BidAgg bid;
                if (bidByType.TryGetValue(b.TYPE_ID, out bid))
                {
                    row.BID_AMOUNT = bid.BidAmount;
                    row.BID_IMPORTED_AMOUNT = bid.ImportedAmount;
                    row.BID_REMAIN_AMOUNT = bid.BidAmount - bid.ImportedAmount;
                    row.EXP_PRICE_VAT = bid.ExpPriceVat;
                    row.SUPPLIER_NAME = bid.SupplierName; // nha cung cap lay tu goi thau con hieu luc gan nhat
                }

                result.Add(row);
            }

            return result.OrderBy(o => o.TYPE_NAME).ThenBy(o => o.TYPE_CODE).ToList();
        }

        private bool Validate(List<long> mediStockIds, long fromTime, long toTime)
        {
            // 1. Toi thieu 1 kho
            if (mediStockIds == null || mediStockIds.Count == 0)
            {
                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonKho);
                return false;
            }

            // 2. FROM_TIME phai <= TO_TIME
            if (fromTime > toTime)
            {
                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.StockByWarehouse_TuNgayPhaiNhoHonHoacBangDenNgay);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Khung ket qua = loai CON TON (BEAN) UNION CO NHAP NCC trong ky UNION CO SU DUNG trong ky,
        /// join view danh muc lay mo ta. Loc them theo ma/ten/trang thai neu co.
        /// </summary>
        private List<MediAnticipateBaseRowSDO> GetBaseRows(Source src, string inStocks, long fromTime, long toTime, string typeCode, string typeName, short? isActive)
        {
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();

            sb.Append("SELECT t.ID AS TYPE_ID, t.").Append(src.TypeCodeCol).Append(" AS TYPE_CODE, t.").Append(src.TypeNameCol).Append(" AS TYPE_NAME, ");
            if (src.HasActiveIngr)
            {
                sb.Append("t.").Append(src.ActiveIngrCol).Append(" AS ACTIVE_INGR_BHYT_NAME, ");
            }
            sb.Append("t.CONCENTRA AS CONCENTRA, t.SERVICE_UNIT_NAME AS UNIT_NAME, ");
            if (src.HasUseForm)
            {
                sb.Append("t.").Append(src.UseFormCol).Append(" AS USE_FORM_NAME, ");
            }
            sb.Append("t.MANUFACTURER_NAME AS MANUFACTURER_NAME ");
            sb.Append("FROM ").Append(src.TypeView).Append(" t WHERE t.ID IN (");

            // (A) con ton trong BEAN
            sb.Append("SELECT DISTINCT ").Append(src.BeanTypeIdCol).Append(" FROM ").Append(src.BeanTable).Append(" ")
              .Append("WHERE IS_DELETE = 0 AND ").Append(src.BeanTypeIdCol).Append(" IS NOT NULL AND MEDI_STOCK_ID IN ").Append(inStocks);

            // (B) co nhap NCC da hoan thanh trong ky
            sb.Append(" UNION SELECT DISTINCT ").Append(src.ViewTypeIdCol).Append(" FROM ").Append(src.ImpView).Append(" ")
              .Append("WHERE IS_DELETE = 0 AND ").Append(src.ViewTypeIdCol).Append(" IS NOT NULL AND MEDI_STOCK_ID IN ").Append(inStocks);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT);
            sb.Append(" AND IMP_MEST_STT_ID = :param").Append(ps.Count);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC);
            sb.Append(" AND IMP_MEST_TYPE_ID = :param").Append(ps.Count);
            ps.Add(fromTime);
            sb.Append(" AND IMP_TIME >= :param").Append(ps.Count);
            ps.Add(toTime);
            sb.Append(" AND IMP_TIME <= :param").Append(ps.Count);

            // (C) co su dung (xuat da hoan thanh, khac CK/HPKP) trong ky
            sb.Append(" UNION SELECT DISTINCT ").Append(src.ViewTypeIdCol).Append(" FROM ").Append(src.ExpView).Append(" ")
              .Append("WHERE IS_DELETE = 0 AND ").Append(src.ViewTypeIdCol).Append(" IS NOT NULL AND IS_EXPORT = 1 AND TDL_MEDI_STOCK_ID IN ").Append(inStocks);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE);
            sb.Append(" AND EXP_MEST_STT_ID = :param").Append(ps.Count);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__CK);
            sb.Append(" AND EXP_MEST_TYPE_ID NOT IN (:param").Append(ps.Count);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__HPKP);
            sb.Append(", :param").Append(ps.Count).Append(")");
            ps.Add(fromTime);
            sb.Append(" AND EXP_TIME >= :param").Append(ps.Count);
            ps.Add(toTime);
            sb.Append(" AND EXP_TIME <= :param").Append(ps.Count);

            sb.Append(")"); // close t.ID IN ( ... )

            if (!string.IsNullOrEmpty(typeCode))
            {
                ps.Add("%" + typeCode.Trim().ToUpper() + "%");
                sb.Append(" AND UPPER(t.").Append(src.TypeCodeCol).Append(") LIKE :param").Append(ps.Count);
            }
            if (!string.IsNullOrEmpty(typeName))
            {
                ps.Add("%" + typeName.Trim().ToUpper() + "%");
                sb.Append(" AND UPPER(t.").Append(src.TypeNameCol).Append(") LIKE :param").Append(ps.Count);
            }
            if (isActive.HasValue)
            {
                ps.Add(isActive.Value);
                sb.Append(" AND t.IS_ACTIVE = :param").Append(ps.Count);
            }

            return DAOWorker.SqlDAO.GetSql<MediAnticipateBaseRowSDO>(sb.ToString(), ps.ToArray());
        }

        /// <summary>Ton thuc hien tai (BEAN) gom theo loai. IS_DELETE = 0, khong loc IS_ACTIVE.</summary>
        private Dictionary<long, decimal> SumBeanByType(Source src, string inStocks)
        {
            string sql = "SELECT " + src.BeanTypeIdCol + " AS TYPE_ID, SUM(AMOUNT) AS QUANTITY FROM " + src.BeanTable
                + " WHERE IS_DELETE = 0 AND " + src.BeanTypeIdCol + " IS NOT NULL AND MEDI_STOCK_ID IN " + inStocks
                + " GROUP BY " + src.BeanTypeIdCol;
            return ToDict(DAOWorker.SqlDAO.GetSql<MediAnticipateTypeAggrSDO>(sql));
        }

        /// <summary>
        /// Tong so luong nhap/xuat GROUP BY theo loai - 1 truy van.
        /// geTime: can duoi (&gt;=); leTime: can tren (&lt;=, null = khong gioi han tren, dung cho quy nguoc ton dau).
        /// Nhap quy theo kho header (MEDI_STOCK_ID); xuat quy theo kho nguon tren detail (TDL_MEDI_STOCK_ID) + IS_EXPORT = 1.
        /// </summary>
        private Dictionary<long, decimal> SumMovementByType(Source src, bool isImport, string inStocks, long geTime, long? leTime, MovementMode mode)
        {
            string view = isImport ? src.ImpView : src.ExpView;
            string timeCol = isImport ? "IMP_TIME" : "EXP_TIME";
            string sttCol = isImport ? "IMP_MEST_STT_ID" : "EXP_MEST_STT_ID";
            string typeCol = isImport ? "IMP_MEST_TYPE_ID" : "EXP_MEST_TYPE_ID";
            string stockCol = isImport ? "MEDI_STOCK_ID" : "TDL_MEDI_STOCK_ID";

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ").Append(src.ViewTypeIdCol).Append(" AS TYPE_ID, SUM(AMOUNT) AS QUANTITY FROM ").Append(view)
              .Append(" WHERE IS_DELETE = 0 AND ").Append(src.ViewTypeIdCol).Append(" IS NOT NULL AND ").Append(stockCol).Append(" IN ").Append(inStocks);
            if (!isImport)
            {
                sb.Append(" AND IS_EXPORT = 1");
            }

            switch (mode)
            {
                case MovementMode.Physical:
                    // Nhap thuc: STT = IMPORT (bat ke loai phieu, ke ca chuyen kho). Xuat thuc: chi IS_EXPORT = 1 (khong loc STT/loai).
                    if (isImport)
                    {
                        ps.Add(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT);
                        sb.Append(" AND ").Append(sttCol).Append(" = :param").Append(ps.Count);
                    }
                    break;

                case MovementMode.SupplierImport:
                    ps.Add(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT);
                    sb.Append(" AND ").Append(sttCol).Append(" = :param").Append(ps.Count);
                    ps.Add(IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC);
                    sb.Append(" AND ").Append(typeCol).Append(" = :param").Append(ps.Count);
                    break;

                case MovementMode.UsageExport:
                    ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE);
                    sb.Append(" AND ").Append(sttCol).Append(" = :param").Append(ps.Count);
                    ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__CK);
                    sb.Append(" AND ").Append(typeCol).Append(" NOT IN (:param").Append(ps.Count);
                    ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__HPKP);
                    sb.Append(", :param").Append(ps.Count).Append(")");
                    break;
            }

            ps.Add(geTime);
            sb.Append(" AND ").Append(timeCol).Append(" >= :param").Append(ps.Count);
            if (leTime.HasValue)
            {
                ps.Add(leTime.Value);
                sb.Append(" AND ").Append(timeCol).Append(" <= :param").Append(ps.Count);
            }

            sb.Append(" GROUP BY ").Append(src.ViewTypeIdCol);
            return ToDict(DAOWorker.SqlDAO.GetSql<MediAnticipateTypeAggrSDO>(sb.ToString(), ps.ToArray()));
        }

        /// <summary>
        /// So su dung theo (loai, thang duong lich yyyyMM) - cung bo loc voi "So su dung"
        /// (STT=DONE, IS_EXPORT=1, khac CK/HPKP). Tra ve dong thoi tong su dung/loai va thang xuat cao nhat/loai.
        /// </summary>
        private void LoadUsage(Source src, string inStocks, long fromTime, long toTime, out Dictionary<long, decimal> usedByType, out Dictionary<long, MonthMax> maxByType)
        {
            usedByType = new Dictionary<long, decimal>();
            maxByType = new Dictionary<long, MonthMax>();

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ").Append(src.ViewTypeIdCol).Append(" AS TYPE_ID, FLOOR(EXP_TIME / 100000000) AS YM, SUM(AMOUNT) AS QUANTITY ")
              .Append("FROM ").Append(src.ExpView).Append(" ")
              .Append("WHERE IS_DELETE = 0 AND ").Append(src.ViewTypeIdCol).Append(" IS NOT NULL AND IS_EXPORT = 1 AND EXP_TIME IS NOT NULL AND TDL_MEDI_STOCK_ID IN ").Append(inStocks);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE);
            sb.Append(" AND EXP_MEST_STT_ID = :param").Append(ps.Count);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__CK);
            sb.Append(" AND EXP_MEST_TYPE_ID NOT IN (:param").Append(ps.Count);
            ps.Add(IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__HPKP);
            sb.Append(", :param").Append(ps.Count).Append(")");
            ps.Add(fromTime);
            sb.Append(" AND EXP_TIME >= :param").Append(ps.Count);
            ps.Add(toTime);
            sb.Append(" AND EXP_TIME <= :param").Append(ps.Count);
            sb.Append(" GROUP BY ").Append(src.ViewTypeIdCol).Append(", FLOOR(EXP_TIME / 100000000)");

            List<MediAnticipateMonthAggrSDO> rows = DAOWorker.SqlDAO.GetSql<MediAnticipateMonthAggrSDO>(sb.ToString(), ps.ToArray());
            if (rows == null)
            {
                return;
            }

            foreach (var r in rows)
            {
                // Tong su dung theo loai
                decimal cur;
                usedByType[r.TYPE_ID] = (usedByType.TryGetValue(r.TYPE_ID, out cur) ? cur : 0m) + r.QUANTITY;

                // Thang xuat cao nhat theo loai (tie-break: thang muon hon => yyyyMM lon hon)
                long ym = r.YM.HasValue ? (long)r.YM.Value : 0L;
                int month = (int)(ym % 100L);
                MonthMax mm;
                bool seen = maxByType.TryGetValue(r.TYPE_ID, out mm);
                if (!seen
                    || r.QUANTITY > mm.Quantity
                    || (r.QUANTITY == mm.Quantity && ym > mm.Ym))
                {
                    maxByType[r.TYPE_ID] = new MonthMax { Quantity = r.QUANTITY, Month = month, Ym = ym };
                }
            }
        }

        /// <summary>
        /// So lieu thau con hieu luc (IS_ACTIVE = 1, VALID_TIME chua/da qua theo SYSDATE), gom theo loai.
        /// SL thau = SUM(AMOUNT) moi dong thau; da nhap = SUM IN_AMOUNT tinh 1 lan tren moi (bid, type);
        /// gia sau VAT + nha cung cap lay tu goi thau con hieu luc gan nhat (VALID_FROM_TIME lon nhat).
        /// </summary>
        private Dictionary<long, BidAgg> LoadBid(Source src, string typeCode, string typeName)
        {
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ").Append(src.ViewTypeIdCol).Append(" AS TYPE_ID, BID_ID AS BID_ID, AMOUNT AS AMOUNT, IN_AMOUNT AS IN_AMOUNT, ")
              .Append("IMP_PRICE AS IMP_PRICE, IMP_VAT_RATIO AS IMP_VAT_RATIO, VALID_FROM_TIME AS VALID_FROM_TIME, SUPPLIER_NAME AS SUPPLIER_NAME ")
              .Append("FROM ").Append(src.BidView).Append(" ")
              .Append("WHERE IS_DELETE = 0 AND IS_ACTIVE = 1 ")
              .Append("AND (VALID_FROM_TIME IS NULL OR VALID_FROM_TIME <= TO_NUMBER(TO_CHAR(SYSDATE, 'YYYYMMDDHH24MISS'))) ")
              .Append("AND (VALID_TO_TIME IS NULL OR VALID_TO_TIME >= TO_NUMBER(TO_CHAR(SYSDATE, 'YYYYMMDDHH24MISS')))");
            if (!string.IsNullOrEmpty(typeCode))
            {
                ps.Add("%" + typeCode.Trim().ToUpper() + "%");
                sb.Append(" AND UPPER(").Append(src.TypeCodeCol).Append(") LIKE :param").Append(ps.Count);
            }
            if (!string.IsNullOrEmpty(typeName))
            {
                ps.Add("%" + typeName.Trim().ToUpper() + "%");
                sb.Append(" AND UPPER(").Append(src.TypeNameCol).Append(") LIKE :param").Append(ps.Count);
            }

            List<MediAnticipateBidRowSDO> rows = ps.Count > 0
                ? DAOWorker.SqlDAO.GetSql<MediAnticipateBidRowSDO>(sb.ToString(), ps.ToArray())
                : DAOWorker.SqlDAO.GetSql<MediAnticipateBidRowSDO>(sb.ToString());

            Dictionary<long, BidAgg> dict = new Dictionary<long, BidAgg>();
            if (rows == null)
            {
                return dict;
            }

            foreach (var g in rows.GroupBy(o => o.TYPE_ID))
            {
                // SL trung thau = tong AMOUNT moi dong thau.
                decimal bidAmount = g.Sum(o => o.AMOUNT);

                // Da nhap: IN_AMOUNT giong nhau tren moi dong cung (bid, type) => tinh 1 lan tren moi BID_ID.
                decimal importedAmount = g.GroupBy(o => o.BID_ID)
                                          .Sum(bg => bg.First().IN_AMOUNT ?? 0m);

                // Goi thau con hieu luc gan nhat (VALID_FROM_TIME lon nhat) lam dai dien cho gia/NCC.
                var rep = g.OrderByDescending(o => o.VALID_FROM_TIME ?? long.MinValue)
                           .ThenByDescending(o => o.BID_ID)
                           .First();

                dict[g.Key] = new BidAgg
                {
                    BidAmount = bidAmount,
                    ImportedAmount = importedAmount,
                    ExpPriceVat = (rep.IMP_PRICE ?? 0m) * (1m + (rep.IMP_VAT_RATIO ?? 0m)),
                    SupplierName = rep.SUPPLIER_NAME
                };
            }

            return dict;
        }

        private static Dictionary<long, decimal> ToDict(List<MediAnticipateTypeAggrSDO> rows)
        {
            Dictionary<long, decimal> dict = new Dictionary<long, decimal>();
            if (rows != null)
            {
                foreach (var r in rows)
                {
                    dict[r.TYPE_ID] = r.QUANTITY;
                }
            }
            return dict;
        }

        private static decimal GetValue(Dictionary<long, decimal> dict, long key)
        {
            decimal v;
            return dict != null && dict.TryGetValue(key, out v) ? v : 0m;
        }

        private class MonthMax
        {
            public decimal Quantity { get; set; }
            public int Month { get; set; }
            public long Ym { get; set; }
        }

        private class BidAgg
        {
            public decimal BidAmount { get; set; }
            public decimal ImportedAmount { get; set; }
            public decimal ExpPriceVat { get; set; }
            public string SupplierName { get; set; }
        }
    }
}
