using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Dong tong hop doc bang SQL tho cho so tham khao / so du cung ung. Moi cau SELECT phai tra du 5 cot
    /// </summary>
    public class HisAnticipateSupplyAmountRow
    {
        public long TYPE_ID { get; set; }
        public decimal IS_MATERIAL { get; set; }
        public decimal? YM { get; set; }
        public decimal AMOUNT { get; set; }
        public decimal AMOUNT_2 { get; set; }
    }

    /// <summary>
    /// So tham khao khi lap du tru cung ung (api/HisAnticipate/GetSupplyReference), cac cot chi doc tren man Lap du tru:
    /// - Ton: tong ton so cac kho chan trong pham vi + kho le khai bao (tam dung ton so, Q04).
    /// - Xuat kho le cho benh nhan 3 thang truoc ky, theo thang thuc xuat; tap loai phieu xuat tam theo de xuat (Q04).
    /// - Da du tru ky tham khao: thang gan nhat (truoc ky dang lap, theo thoi diem duyet) co phieu da duyet cung mat hang + kho (Q01).
    /// - Chua duyet: trong cung cac phieu do, tong max(0, SL xin - SL duyet) (Q02). Chi hien thi.
    /// </summary>
    class HisAnticipateSupplyReference : BusinessBase
    {
        /// <summary>
        /// Phieu xuat cho benh nhan: don phong kham, don dieu tri, don tu truc, phieu linh, xuat ban.
        /// Loai tru chuyen kho, bu co so, hao phi... (cho Q04)
        /// </summary>
        private static readonly List<long> PATIENT_EXP_MEST_TYPE_IDS = new List<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DTT,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN
        };

        internal HisAnticipateSupplyReference()
            : base()
        {
        }

        internal HisAnticipateSupplyReference(CommonParam param)
            : base(param)
        {
        }

        internal List<HisAnticipateSupplyReferenceSDO> Run(HisAnticipateSupplyReferenceFilter filter)
        {
            List<HisAnticipateSupplyReferenceSDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(filter);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, filter.MediStockId);
                valid = valid && this.CheckPeriod(filter.SupplyPeriod);
                if (valid)
                {
                    List<long> metyIds = filter.MedicineTypeIds != null ? filter.MedicineTypeIds.Distinct().ToList() : new List<long>();
                    List<long> matyIds = filter.MaterialTypeIds != null ? filter.MaterialTypeIds.Distinct().ToList() : new List<long>();
                    result = new List<HisAnticipateSupplyReferenceSDO>();
                    if (metyIds.Count == 0 && matyIds.Count == 0)
                    {
                        return result;
                    }

                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    long month1 = HisAnticipateSupplyUtil.AddMonths(filter.SupplyPeriod, -3);
                    long month2 = HisAnticipateSupplyUtil.AddMonths(filter.SupplyPeriod, -2);
                    long month3 = HisAnticipateSupplyUtil.AddMonths(filter.SupplyPeriod, -1);

                    List<long> oddStockIds = HisAnticipateSupplyCFG.ODD_MEDI_STOCK_IDS;
                    List<long> stockIds = HisAnticipateSupplyCFG.MEDI_STOCK_IDS.Union(oddStockIds).ToList();

                    Dictionary<string, decimal> inStock = this.ToDict(this.GetInStock(stockIds, metyIds, matyIds));
                    List<HisAnticipateSupplyAmountRow> exports = this.GetPatientExports(oddStockIds, metyIds, matyIds, month1, filter.SupplyPeriod);
                    List<HisAnticipateSupplyAmountRow> approved = this.GetApprovedHistory(filter.MediStockId, filter.SupplyPeriod, metyIds, matyIds);

                    foreach (long id in metyIds)
                    {
                        result.Add(this.MakeRow(id, false, now, month1, month2, month3, inStock, exports, approved));
                    }
                    foreach (long id in matyIds)
                    {
                        result.Add(this.MakeRow(id, true, now, month1, month2, month3, inStock, exports, approved));
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private bool CheckPeriod(long period)
        {
            if (!HisAnticipateSupplyUtil.IsValidPeriod(period))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KyDuTruKhongHopLe);
                return false;
            }
            return true;
        }

        private HisAnticipateSupplyReferenceSDO MakeRow(long typeId, bool isMaterial, long now, long month1, long month2, long month3,
            Dictionary<string, decimal> inStock, List<HisAnticipateSupplyAmountRow> exports, List<HisAnticipateSupplyAmountRow> approved)
        {
            decimal isMate = isMaterial ? 1 : 0;
            HisAnticipateSupplyReferenceSDO r = new HisAnticipateSupplyReferenceSDO();
            r.TypeId = typeId;
            r.IsMaterial = isMaterial;
            r.StockTime = now;
            decimal stock = 0;
            inStock.TryGetValue(Key(isMaterial, typeId), out stock);
            r.TotalInStock = stock;

            r.Month1 = month1;
            r.Month2 = month2;
            r.Month3 = month3;
            List<HisAnticipateSupplyAmountRow> typeExports = exports.Where(o => o.TYPE_ID == typeId && o.IS_MATERIAL == isMate).ToList();
            r.ExpMonth1 = typeExports.Where(o => o.YM == month1 / 100000000).Sum(o => o.AMOUNT);
            r.ExpMonth2 = typeExports.Where(o => o.YM == month2 / 100000000).Sum(o => o.AMOUNT);
            r.ExpMonth3 = typeExports.Where(o => o.YM == month3 / 100000000).Sum(o => o.AMOUNT);

            List<HisAnticipateSupplyAmountRow> typeApproved = approved.Where(o => o.TYPE_ID == typeId && o.IS_MATERIAL == isMate && o.YM.HasValue).ToList();
            if (typeApproved.Count > 0)
            {
                decimal lastYm = typeApproved.Max(o => o.YM.Value);
                List<HisAnticipateSupplyAmountRow> last = typeApproved.Where(o => o.YM.Value == lastYm).ToList();
                r.LastApprovedMonth = (long)lastYm * 100000000 + 1000000;
                r.LastApprovedAmount = last.Sum(o => o.AMOUNT);
                r.LastUnapprovedAmount = last.Sum(o => o.AMOUNT_2);
            }
            return r;
        }

        private static string Key(bool isMaterial, long typeId)
        {
            return (isMaterial ? "A" : "E") + typeId;
        }

        private Dictionary<string, decimal> ToDict(List<HisAnticipateSupplyAmountRow> rows)
        {
            Dictionary<string, decimal> dic = new Dictionary<string, decimal>();
            if (rows != null)
            {
                foreach (HisAnticipateSupplyAmountRow r in rows)
                {
                    string k = Key(r.IS_MATERIAL == 1, r.TYPE_ID);
                    decimal v = 0;
                    dic.TryGetValue(k, out v);
                    dic[k] = v + r.AMOUNT;
                }
            }
            return dic;
        }

        /// <summary>
        /// Ton so (BEAN, IS_DELETE = 0, khong loc IS_ACTIVE) giong cach tinh ton thuc o so lieu du tru hien co
        /// </summary>
        private List<HisAnticipateSupplyAmountRow> GetInStock(List<long> stockIds, List<long> metyIds, List<long> matyIds)
        {
            string sql = "SELECT TDL_MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, CAST(NULL AS NUMBER) AS YM, NVL(SUM(AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_MEDICINE_BEAN WHERE IS_DELETE = 0 AND " + HisAnticipateSupplyUtil.InClause("MEDI_STOCK_ID", stockIds)
                + " AND " + HisAnticipateSupplyUtil.InClause("TDL_MEDICINE_TYPE_ID", metyIds)
                + " GROUP BY TDL_MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT TDL_MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, CAST(NULL AS NUMBER) AS YM, NVL(SUM(AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_MATERIAL_BEAN WHERE IS_DELETE = 0 AND " + HisAnticipateSupplyUtil.InClause("MEDI_STOCK_ID", stockIds)
                + " AND " + HisAnticipateSupplyUtil.InClause("TDL_MATERIAL_TYPE_ID", matyIds)
                + " GROUP BY TDL_MATERIAL_TYPE_ID";
            return this.Query(sql);
        }

        /// <summary>
        /// Xuat tu kho le cho benh nhan (dong da thuc xuat), gom theo thang thuc xuat trong [fromTime, toTime)
        /// </summary>
        private List<HisAnticipateSupplyAmountRow> GetPatientExports(List<long> oddStockIds, List<long> metyIds, List<long> matyIds, long fromTime, long toTime)
        {
            if (oddStockIds == null || oddStockIds.Count == 0)
            {
                return new List<HisAnticipateSupplyAmountRow>();
            }
            string expMestTypes = HisAnticipateSupplyUtil.InClause("EXME.EXP_MEST_TYPE_ID", PATIENT_EXP_MEST_TYPE_IDS);
            string sql = "SELECT EXMM.TDL_MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, FLOOR(EXMM.EXP_TIME / 100000000) AS YM, NVL(SUM(EXMM.AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_EXP_MEST_MEDICINE EXMM JOIN HIS_EXP_MEST EXME ON EXME.ID = EXMM.EXP_MEST_ID"
                + " WHERE EXMM.IS_EXPORT = 1 AND NVL(EXMM.IS_DELETE, 0) = 0 AND EXMM.EXP_TIME >= :param1 AND EXMM.EXP_TIME < :param2"
                + " AND " + HisAnticipateSupplyUtil.InClause("EXMM.TDL_MEDI_STOCK_ID", oddStockIds)
                + " AND " + HisAnticipateSupplyUtil.InClause("EXMM.TDL_MEDICINE_TYPE_ID", metyIds)
                + " AND " + expMestTypes
                + " GROUP BY EXMM.TDL_MEDICINE_TYPE_ID, FLOOR(EXMM.EXP_TIME / 100000000)"
                + " UNION ALL"
                + " SELECT EXMM.TDL_MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, FLOOR(EXMM.EXP_TIME / 100000000) AS YM, NVL(SUM(EXMM.AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_EXP_MEST_MATERIAL EXMM JOIN HIS_EXP_MEST EXME ON EXME.ID = EXMM.EXP_MEST_ID"
                + " WHERE EXMM.IS_EXPORT = 1 AND NVL(EXMM.IS_DELETE, 0) = 0 AND EXMM.EXP_TIME >= :param3 AND EXMM.EXP_TIME < :param4"
                + " AND " + HisAnticipateSupplyUtil.InClause("EXMM.TDL_MEDI_STOCK_ID", oddStockIds)
                + " AND " + HisAnticipateSupplyUtil.InClause("EXMM.TDL_MATERIAL_TYPE_ID", matyIds)
                + " AND " + expMestTypes
                + " GROUP BY EXMM.TDL_MATERIAL_TYPE_ID, FLOOR(EXMM.EXP_TIME / 100000000)";
            return this.Query(sql, fromTime, toTime, fromTime, toTime);
        }

        /// <summary>
        /// SL duyet / phan xin chua duyet cua cac phieu cung ung da duyet cua kho, duyet truoc ky dang lap, gom theo thang duyet
        /// </summary>
        private List<HisAnticipateSupplyAmountRow> GetApprovedHistory(long mediStockId, long period, List<long> metyIds, List<long> matyIds)
        {
            string sql = "SELECT ANME.MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, FLOOR(ANTI.SUPPLY_APPROVE_TIME / 100000000) AS YM,"
                + " NVL(SUM(NVL(ANME.APPROVAL_AMOUNT, 0)), 0) AS AMOUNT, NVL(SUM(GREATEST(0, ANME.AMOUNT - NVL(ANME.APPROVAL_AMOUNT, 0))), 0) AS AMOUNT_2"
                + " FROM HIS_ANTICIPATE_METY ANME JOIN HIS_ANTICIPATE ANTI ON ANTI.ID = ANME.ANTICIPATE_ID"
                + " WHERE ANTI.SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET
                + " AND NVL(ANTI.IS_DELETE, 0) = 0 AND ANTI.RECEIVE_MEDI_STOCK_ID = :param1 AND ANTI.SUPPLY_APPROVE_TIME < :param2"
                + " AND " + HisAnticipateSupplyUtil.InClause("ANME.MEDICINE_TYPE_ID", metyIds)
                + " GROUP BY ANME.MEDICINE_TYPE_ID, FLOOR(ANTI.SUPPLY_APPROVE_TIME / 100000000)"
                + " UNION ALL"
                + " SELECT ANMA.MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, FLOOR(ANTI.SUPPLY_APPROVE_TIME / 100000000) AS YM,"
                + " NVL(SUM(NVL(ANMA.APPROVAL_AMOUNT, 0)), 0) AS AMOUNT, NVL(SUM(GREATEST(0, ANMA.AMOUNT - NVL(ANMA.APPROVAL_AMOUNT, 0))), 0) AS AMOUNT_2"
                + " FROM HIS_ANTICIPATE_MATY ANMA JOIN HIS_ANTICIPATE ANTI ON ANTI.ID = ANMA.ANTICIPATE_ID"
                + " WHERE ANTI.SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET
                + " AND NVL(ANTI.IS_DELETE, 0) = 0 AND ANTI.RECEIVE_MEDI_STOCK_ID = :param3 AND ANTI.SUPPLY_APPROVE_TIME < :param4"
                + " AND " + HisAnticipateSupplyUtil.InClause("ANMA.MATERIAL_TYPE_ID", matyIds)
                + " GROUP BY ANMA.MATERIAL_TYPE_ID, FLOOR(ANTI.SUPPLY_APPROVE_TIME / 100000000)";
            return this.Query(sql, mediStockId, period, mediStockId, period);
        }

        private List<HisAnticipateSupplyAmountRow> Query(string sql, params object[] args)
        {
            List<HisAnticipateSupplyAmountRow> rows = args != null && args.Length > 0
                ? DAOWorker.SqlDAO.GetSql<HisAnticipateSupplyAmountRow>(sql, args)
                : DAOWorker.SqlDAO.GetSql<HisAnticipateSupplyAmountRow>(sql);
            if (rows == null)
            {
                throw new Exception("Truy van so tham khao cung ung that bai. sql: " + sql);
            }
            return rows;
        }
    }
}
