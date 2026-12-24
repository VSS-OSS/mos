using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Dong tong hop doc bang SQL tho cho luoi Lap don dat hang. AMOUNT phai cho null vi dinh muc co the trong (null khac 0)
    /// </summary>
    public class HisSupplyOrderItemRow
    {
        public long TYPE_ID { get; set; }
        public decimal SOURCE { get; set; }
        public decimal? AMOUNT { get; set; }
    }

    /// <summary>
    /// Dong nha cung cap theo hop dong cua 1 mat hang
    /// </summary>
    public class HisSupplyOrderContractRow
    {
        public long TYPE_ID { get; set; }
        public long SUPPLIER_ID { get; set; }
    }

    /// <summary>
    /// Toan bo mat hang cua kho kem so lieu cho man Lap don dat hang (api/HisSupplyOrder/GetItemOfStock), mot lan goi.
    /// Nguon: 1 ton, 2 dinh muc, 3 xuat trong ky, 4 du tru trong ky, 5 tung nhap, 6 thau.
    /// Nguon 1-5 va GetBalance tao dong IsOfStock = true. Nguon 6 va NCC hop dong gan vao dong da co;
    /// chua co thi tao dong IsOfStock = false, de may tram biet Thau va NCC khi nguoi dung them tay mat hang chua tung thuoc kho.
    /// </summary>
    class HisSupplyOrderItemOfStock : BusinessBase
    {
        private const decimal SOURCE__IN_STOCK = 1;
        private const decimal SOURCE__ALERT_MAX = 2;
        private const decimal SOURCE__EXPORT = 3;
        private const decimal SOURCE__ANTICIPATE = 4;
        private const decimal SOURCE__IMPORTED = 5;
        private const decimal SOURCE__BID = 6;

        internal HisSupplyOrderItemOfStock()
            : base()
        {
        }

        internal HisSupplyOrderItemOfStock(CommonParam param)
            : base(param)
        {
        }

        internal List<HisSupplyOrderItemOfStockSDO> Run(HisSupplyOrderItemOfStockFilter filter)
        {
            List<HisSupplyOrderItemOfStockSDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(filter);
                if (valid && filter.MediStockId <= 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonKho);
                    valid = false;
                }
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, filter.MediStockId);
                valid = valid && this.CheckTime(filter);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    //Den ngay / han nhap luu dang 000000 nen so voi dau ngay hom nay, so voi gio hien tai thi het han som mot ngay
                    long today = now / 1000000 * 1000000;

                    Dictionary<string, HisSupplyOrderItemOfStockSDO> map = new Dictionary<string, HisSupplyOrderItemOfStockSDO>();
                    this.AddRows(map, false, this.GetMedicineRows(filter, now, today));
                    this.AddRows(map, true, this.GetMaterialRows(filter, now, today));
                    this.AddContracts(map, false, this.GetMedicineContracts(now, today));
                    this.AddContracts(map, true, this.GetMaterialContracts(now, today));

                    //Truyen 2 danh sach rong: tra moi mat hang cua kho co F, O hoac N khac 0
                    foreach (KeyValuePair<string, HisSupplyOrderBalanceSDO> b in HisSupplyOrderUtil.GetBalance(filter.MediStockId, null, null))
                    {
                        HisSupplyOrderItemOfStockSDO item = this.GetOrAdd(map, b.Value.IsMaterial, b.Value.TypeId, true);
                        item.ApprovedAmount = b.Value.ApprovedAmount;
                        item.OrderedAmount = b.Value.OrderedAmount;
                        item.RemainAmount = b.Value.RemainAmount;
                        item.NewAmount = b.Value.NewAmount;
                    }
                    result = map.Values.ToList();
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

        private bool CheckTime(HisSupplyOrderItemOfStockFilter filter)
        {
            if (filter.FromTime > 0 && filter.ToTime > 0 && filter.FromTime > filter.ToTime)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_TuNgayLonHonDenNgay);
                return false;
            }
            return true;
        }

        private HisSupplyOrderItemOfStockSDO GetOrAdd(Dictionary<string, HisSupplyOrderItemOfStockSDO> map, bool isMaterial, long typeId, bool isOfStock)
        {
            string key = HisSupplyOrderUtil.Key(isMaterial, typeId);
            HisSupplyOrderItemOfStockSDO item = null;
            if (!map.TryGetValue(key, out item))
            {
                item = new HisSupplyOrderItemOfStockSDO();
                item.TypeId = typeId;
                item.IsMaterial = isMaterial;
                item.ContractSupplierIds = new List<long>();
                map[key] = item;
            }
            if (isOfStock)
            {
                item.IsOfStock = true;
            }
            return item;
        }

        private void AddRows(Dictionary<string, HisSupplyOrderItemOfStockSDO> map, bool isMaterial, List<HisSupplyOrderItemRow> rows)
        {
            foreach (HisSupplyOrderItemRow r in rows)
            {
                //Nguon thau khong chung to mat hang thuoc kho
                bool isOfStock = r.SOURCE != SOURCE__BID;
                HisSupplyOrderItemOfStockSDO item = this.GetOrAdd(map, isMaterial, r.TYPE_ID, isOfStock);
                if (r.SOURCE == SOURCE__IN_STOCK)
                {
                    item.InStockAmount += r.AMOUNT ?? 0;
                }
                else if (r.SOURCE == SOURCE__ALERT_MAX)
                {
                    //Dinh muc null khac 0: chi gan khi co gia tri
                    if (r.AMOUNT.HasValue)
                    {
                        item.AlertMaxInStock = r.AMOUNT.Value;
                    }
                }
                else if (r.SOURCE == SOURCE__EXPORT)
                {
                    item.ExpAmount += r.AMOUNT ?? 0;
                }
                else if (r.SOURCE == SOURCE__ANTICIPATE)
                {
                    item.AnticipateAmount += r.AMOUNT ?? 0;
                }
                else if (r.SOURCE == SOURCE__BID)
                {
                    item.IsInBid = true;
                }
            }
        }

        private void AddContracts(Dictionary<string, HisSupplyOrderItemOfStockSDO> map, bool isMaterial, List<HisSupplyOrderContractRow> rows)
        {
            foreach (HisSupplyOrderContractRow r in rows)
            {
                HisSupplyOrderItemOfStockSDO item = this.GetOrAdd(map, isMaterial, r.TYPE_ID, false);
                if (!item.ContractSupplierIds.Contains(r.SUPPLIER_ID))
                {
                    item.ContractSupplierIds.Add(r.SUPPLIER_ID);
                }
            }
        }

        private List<HisSupplyOrderItemRow> GetMedicineRows(HisSupplyOrderItemOfStockFilter filter, long now, long today)
        {
            string sql = "SELECT TDL_MEDICINE_TYPE_ID AS TYPE_ID, 1 AS SOURCE, SUM(AMOUNT) AS AMOUNT"
                + " FROM HIS_MEDICINE_BEAN"
                + " WHERE IS_DELETE = 0 AND MEDI_STOCK_ID = :param1 AND TDL_MEDICINE_TYPE_ID IS NOT NULL"
                + " GROUP BY TDL_MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT MEDICINE_TYPE_ID, 2, MAX(ALERT_MAX_IN_STOCK)"
                + " FROM HIS_MEDI_STOCK_METY"
                + " WHERE NVL(IS_DELETE, 0) = 0 AND MEDI_STOCK_ID = :param2"
                + " GROUP BY MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT TDL_MEDICINE_TYPE_ID, 3, SUM(AMOUNT)"
                + " FROM HIS_EXP_MEST_MEDICINE"
                + " WHERE IS_EXPORT = 1 AND NVL(IS_DELETE, 0) = 0 AND TDL_MEDICINE_TYPE_ID IS NOT NULL"
                + " AND TDL_MEDI_STOCK_ID = :param3 AND EXP_TIME >= :param4 AND EXP_TIME <= :param5"
                + " GROUP BY TDL_MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT ANME.MEDICINE_TYPE_ID, 4, SUM(NVL(ANME.APPROVAL_AMOUNT, 0))"
                + " FROM HIS_ANTICIPATE_METY ANME JOIN HIS_ANTICIPATE ANTI ON ANTI.ID = ANME.ANTICIPATE_ID"
                + " WHERE ANTI.SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET
                + " AND NVL(ANTI.IS_DELETE, 0) = 0 AND ANTI.RECEIVE_MEDI_STOCK_ID = :param6"
                + " AND ANTI.SUPPLY_APPROVE_TIME >= :param7 AND ANTI.SUPPLY_APPROVE_TIME <= :param8"
                + " GROUP BY ANME.MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT DISTINCT MEDI.MEDICINE_TYPE_ID, 5, 0"
                + " FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MEDICINE IMMM ON IMMM.IMP_MEST_ID = IMME.ID"
                + " JOIN HIS_MEDICINE MEDI ON MEDI.ID = IMMM.MEDICINE_ID"
                + " WHERE IMME.MEDI_STOCK_ID = :param9 AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMM.IS_DELETE, 0) = 0"
                + " UNION ALL"
                + " SELECT DISTINCT BIMT.MEDICINE_TYPE_ID, 6, 1"
                + " FROM HIS_BID_MEDICINE_TYPE BIMT JOIN HIS_BID BID ON BID.ID = BIMT.BID_ID"
                + " WHERE BIMT.IS_ACTIVE = 1 AND NVL(BIMT.IS_DELETE, 0) = 0 AND BID.IS_ACTIVE = 1 AND NVL(BID.IS_DELETE, 0) = 0"
                + " AND (BID.VALID_FROM_TIME IS NULL OR BID.VALID_FROM_TIME <= :param10)"
                + " AND (BID.VALID_TO_TIME IS NULL OR BID.VALID_TO_TIME >= :param11)";
            return this.QueryItems(sql, filter.MediStockId, filter.MediStockId, filter.MediStockId, filter.FromTime, filter.ToTime,
                filter.MediStockId, filter.FromTime, filter.ToTime, filter.MediStockId, now, today);
        }

        private List<HisSupplyOrderItemRow> GetMaterialRows(HisSupplyOrderItemOfStockFilter filter, long now, long today)
        {
            string sql = "SELECT TDL_MATERIAL_TYPE_ID AS TYPE_ID, 1 AS SOURCE, SUM(AMOUNT) AS AMOUNT"
                + " FROM HIS_MATERIAL_BEAN"
                + " WHERE IS_DELETE = 0 AND MEDI_STOCK_ID = :param1 AND TDL_MATERIAL_TYPE_ID IS NOT NULL"
                + " GROUP BY TDL_MATERIAL_TYPE_ID"
                + " UNION ALL"
                + " SELECT MATERIAL_TYPE_ID, 2, MAX(ALERT_MAX_IN_STOCK)"
                + " FROM HIS_MEDI_STOCK_MATY"
                + " WHERE NVL(IS_DELETE, 0) = 0 AND MEDI_STOCK_ID = :param2"
                + " GROUP BY MATERIAL_TYPE_ID"
                + " UNION ALL"
                + " SELECT TDL_MATERIAL_TYPE_ID, 3, SUM(AMOUNT)"
                + " FROM HIS_EXP_MEST_MATERIAL"
                + " WHERE IS_EXPORT = 1 AND NVL(IS_DELETE, 0) = 0 AND TDL_MATERIAL_TYPE_ID IS NOT NULL"
                + " AND TDL_MEDI_STOCK_ID = :param3 AND EXP_TIME >= :param4 AND EXP_TIME <= :param5"
                + " GROUP BY TDL_MATERIAL_TYPE_ID"
                + " UNION ALL"
                + " SELECT ANMA.MATERIAL_TYPE_ID, 4, SUM(NVL(ANMA.APPROVAL_AMOUNT, 0))"
                + " FROM HIS_ANTICIPATE_MATY ANMA JOIN HIS_ANTICIPATE ANTI ON ANTI.ID = ANMA.ANTICIPATE_ID"
                + " WHERE ANTI.SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET
                + " AND NVL(ANTI.IS_DELETE, 0) = 0 AND ANTI.RECEIVE_MEDI_STOCK_ID = :param6"
                + " AND ANTI.SUPPLY_APPROVE_TIME >= :param7 AND ANTI.SUPPLY_APPROVE_TIME <= :param8"
                + " GROUP BY ANMA.MATERIAL_TYPE_ID"
                + " UNION ALL"
                + " SELECT DISTINCT MATE.MATERIAL_TYPE_ID, 5, 0"
                + " FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MATERIAL IMMA ON IMMA.IMP_MEST_ID = IMME.ID"
                + " JOIN HIS_MATERIAL MATE ON MATE.ID = IMMA.MATERIAL_ID"
                + " WHERE IMME.MEDI_STOCK_ID = :param9 AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMA.IS_DELETE, 0) = 0"
                + " UNION ALL"
                //Dong thau cua vat tu co the khai theo vat tu anh xa
                + " SELECT DISTINCT MATY.ID, 6, 1"
                + " FROM HIS_BID_MATERIAL_TYPE BIMT JOIN HIS_BID BID ON BID.ID = BIMT.BID_ID"
                + " JOIN HIS_MATERIAL_TYPE MATY ON MATY.ID = BIMT.MATERIAL_TYPE_ID"
                + " OR (BIMT.MATERIAL_TYPE_ID IS NULL AND MATY.MATERIAL_TYPE_MAP_ID = BIMT.MATERIAL_TYPE_MAP_ID)"
                + " WHERE BIMT.IS_ACTIVE = 1 AND NVL(BIMT.IS_DELETE, 0) = 0 AND BID.IS_ACTIVE = 1 AND NVL(BID.IS_DELETE, 0) = 0"
                + " AND (BID.VALID_FROM_TIME IS NULL OR BID.VALID_FROM_TIME <= :param10)"
                + " AND (BID.VALID_TO_TIME IS NULL OR BID.VALID_TO_TIME >= :param11)";
            return this.QueryItems(sql, filter.MediStockId, filter.MediStockId, filter.MediStockId, filter.FromTime, filter.ToTime,
                filter.MediStockId, filter.FromTime, filter.ToTime, filter.MediStockId, now, today);
        }

        private List<HisSupplyOrderContractRow> GetMedicineContracts(long now, long today)
        {
            string sql = "SELECT DISTINCT MCME.MEDICINE_TYPE_ID AS TYPE_ID, MECO.SUPPLIER_ID AS SUPPLIER_ID"
                + " FROM HIS_MEDI_CONTRACT_METY MCME JOIN HIS_MEDICAL_CONTRACT MECO ON MECO.ID = MCME.MEDICAL_CONTRACT_ID"
                + " WHERE MECO.IS_ACTIVE = 1 AND NVL(MECO.IS_DELETE, 0) = 0 AND NVL(MCME.IS_DELETE, 0) = 0"
                + " AND MECO.BID_ID IS NOT NULL"
                + " AND (MECO.VALID_FROM_DATE IS NULL OR MECO.VALID_FROM_DATE <= :param1)"
                + " AND (MECO.VALID_TO_DATE IS NULL OR MECO.VALID_TO_DATE >= :param2)"
                + " AND (MCME.IMP_EXPIRED_DATE IS NULL OR MCME.IMP_EXPIRED_DATE >= :param3)";
            return this.QueryContracts(sql, now, today, today);
        }

        private List<HisSupplyOrderContractRow> GetMaterialContracts(long now, long today)
        {
            string sql = "SELECT DISTINCT MCMA.MATERIAL_TYPE_ID AS TYPE_ID, MECO.SUPPLIER_ID AS SUPPLIER_ID"
                + " FROM HIS_MEDI_CONTRACT_MATY MCMA JOIN HIS_MEDICAL_CONTRACT MECO ON MECO.ID = MCMA.MEDICAL_CONTRACT_ID"
                + " WHERE MECO.IS_ACTIVE = 1 AND NVL(MECO.IS_DELETE, 0) = 0 AND NVL(MCMA.IS_DELETE, 0) = 0"
                + " AND MECO.BID_ID IS NOT NULL"
                + " AND (MECO.VALID_FROM_DATE IS NULL OR MECO.VALID_FROM_DATE <= :param1)"
                + " AND (MECO.VALID_TO_DATE IS NULL OR MECO.VALID_TO_DATE >= :param2)"
                + " AND (MCMA.IMP_EXPIRED_DATE IS NULL OR MCMA.IMP_EXPIRED_DATE >= :param3)";
            return this.QueryContracts(sql, now, today, today);
        }

        /// <summary>
        /// GetSql tra null khi cau SQL loi: phai nem loi, neu khong luoi hien toan 0
        /// </summary>
        private List<HisSupplyOrderItemRow> QueryItems(string sql, params object[] args)
        {
            List<HisSupplyOrderItemRow> rows = DAOWorker.SqlDAO.GetSql<HisSupplyOrderItemRow>(sql, args);
            if (rows == null)
            {
                throw new Exception("Truy van mat hang cua kho that bai. sql: " + sql);
            }
            return rows;
        }

        private List<HisSupplyOrderContractRow> QueryContracts(string sql, params object[] args)
        {
            List<HisSupplyOrderContractRow> rows = DAOWorker.SqlDAO.GetSql<HisSupplyOrderContractRow>(sql, args);
            if (rows == null)
            {
                throw new Exception("Truy van nha cung cap theo hop dong that bai. sql: " + sql);
            }
            return rows;
        }
    }
}
