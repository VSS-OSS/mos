using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMedicineType;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    static class HisSupplyOrderDetailUtil
    {
        /// <summary>
        /// Dong don kem ma/ten mat hang, don vi tinh, don vi nhap va luong da ve / da nhap theo phieu nhap doi chieu don.
        /// Da ve: phieu o Yeu cau hoac Da duyet. Da nhap: phieu da thuc nhap.
        /// </summary>
        internal static List<HisSupplyOrderDetailSDO> GetDetailSDOs(List<long> orderIds)
        {
            List<HisSupplyOrderDetailSDO> result = new List<HisSupplyOrderDetailSDO>();
            if (orderIds == null || orderIds.Count == 0)
            {
                return result;
            }
            HisSupplyOrderDetailFilterQuery filter = new HisSupplyOrderDetailFilterQuery();
            filter.SUPPLY_ORDER_IDs = orderIds.Distinct().ToList();
            List<HIS_SUPPLY_ORDER_DETAIL> details = new HisSupplyOrderDetailGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER_DETAIL>();
            if (details.Count == 0)
            {
                return result;
            }

            List<long> metyIds = details.Where(o => o.MEDICINE_TYPE_ID.HasValue).Select(o => o.MEDICINE_TYPE_ID.Value).Distinct().ToList();
            List<long> matyIds = details.Where(o => o.MATERIAL_TYPE_ID.HasValue).Select(o => o.MATERIAL_TYPE_ID.Value).Distinct().ToList();
            Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes = ((metyIds.Count > 0 ? new HisMedicineTypeGet().GetByIds(metyIds) : null) ?? new List<HIS_MEDICINE_TYPE>()).ToDictionary(o => o.ID);
            Dictionary<long, HIS_MATERIAL_TYPE> materialTypes = ((matyIds.Count > 0 ? new HisMaterialTypeGet().GetByIds(matyIds) : null) ?? new List<HIS_MATERIAL_TYPE>()).ToDictionary(o => o.ID);
            Dictionary<long, HIS_SERVICE_UNIT> units = (HisServiceUnitCFG.DATA ?? new List<HIS_SERVICE_UNIT>()).GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
            List<HisAnticipateSupplyAmountRow> amounts = GetImpAmounts(filter.SUPPLY_ORDER_IDs);

            foreach (HIS_SUPPLY_ORDER_DETAIL d in details.OrderBy(o => o.ID))
            {
                HisSupplyOrderDetailSDO s = new HisSupplyOrderDetailSDO();
                s.ID = d.ID;
                s.SUPPLY_ORDER_ID = d.SUPPLY_ORDER_ID;
                s.MEDICINE_TYPE_ID = d.MEDICINE_TYPE_ID;
                s.MATERIAL_TYPE_ID = d.MATERIAL_TYPE_ID;
                s.AMOUNT = d.AMOUNT;
                s.IMP_UNIT_AMOUNT = d.IMP_UNIT_AMOUNT;
                s.IMP_UNIT_CONVERT_RATIO = d.IMP_UNIT_CONVERT_RATIO;
                s.IMP_PRICE = d.IMP_PRICE;
                s.IMP_VAT_RATIO = d.IMP_VAT_RATIO;
                s.REMAIN_AMOUNT_BEFORE = d.REMAIN_AMOUNT_BEFORE;
                s.IS_URGENT = d.IS_URGENT;
                s.IS_BID = d.IS_BID;
                s.NOTE = d.NOTE;
                s.MODIFY_TIME = d.MODIFY_TIME;
                s.IS_MATERIAL = d.MATERIAL_TYPE_ID.HasValue;
                s.TYPE_ID = d.MATERIAL_TYPE_ID ?? d.MEDICINE_TYPE_ID ?? 0;
                long? serviceUnitId = null;
                long? impUnitId = null;
                if (s.IS_MATERIAL)
                {
                    HIS_MATERIAL_TYPE t = null;
                    if (materialTypes.TryGetValue(s.TYPE_ID, out t))
                    {
                        s.TYPE_CODE = t.MATERIAL_TYPE_CODE;
                        s.TYPE_NAME = t.MATERIAL_TYPE_NAME;
                        s.CONCENTRA = t.CONCENTRA;
                        s.PACKING_TYPE_NAME = t.PACKING_TYPE_NAME;
                        serviceUnitId = t.TDL_SERVICE_UNIT_ID;
                        impUnitId = t.IMP_UNIT_ID;
                    }
                }
                else
                {
                    HIS_MEDICINE_TYPE t = null;
                    if (medicineTypes.TryGetValue(s.TYPE_ID, out t))
                    {
                        s.TYPE_CODE = t.MEDICINE_TYPE_CODE;
                        s.TYPE_NAME = t.MEDICINE_TYPE_NAME;
                        s.CONCENTRA = t.CONCENTRA;
                        s.PACKING_TYPE_NAME = t.PACKING_TYPE_NAME;
                        serviceUnitId = t.TDL_SERVICE_UNIT_ID;
                        impUnitId = t.IMP_UNIT_ID;
                    }
                }
                HIS_SERVICE_UNIT unit = null;
                if (serviceUnitId.HasValue && units.TryGetValue(serviceUnitId.Value, out unit))
                {
                    s.SERVICE_UNIT_CODE = unit.SERVICE_UNIT_CODE;
                    s.SERVICE_UNIT_NAME = unit.SERVICE_UNIT_NAME;
                }
                if (impUnitId.HasValue && units.TryGetValue(impUnitId.Value, out unit))
                {
                    s.IMP_UNIT_NAME = unit.SERVICE_UNIT_NAME;
                }
                decimal isMate = s.IS_MATERIAL ? 1 : 0;
                HisAnticipateSupplyAmountRow a = amounts.FirstOrDefault(o => o.YM == d.SUPPLY_ORDER_ID && o.TYPE_ID == s.TYPE_ID && o.IS_MATERIAL == isMate);
                if (a != null)
                {
                    s.ARRIVED_AMOUNT = a.AMOUNT;
                    s.IMPORTED_AMOUNT = a.AMOUNT_2;
                }
                result.Add(s);
            }
            return result;
        }

        /// <summary>
        /// Luong theo (don, mat hang) cua cac phieu nhap doi chieu don (cot YM chua id don):
        /// AMOUNT = phieu Yeu cau / Da duyet (da ve), AMOUNT_2 = phieu da thuc nhap
        /// </summary>
        private static List<HisAnticipateSupplyAmountRow> GetImpAmounts(List<long> orderIds)
        {
            string inOrder = HisAnticipateSupplyUtil.InClause("IMME.SUPPLY_ORDER_ID", orderIds);
            string arrived = IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__REQUEST + ", " + IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__APPROVAL;
            long imported = IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT;
            string sql = "SELECT MEDI.MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, IMME.SUPPLY_ORDER_ID AS YM,"
                + " NVL(SUM(CASE WHEN IMME.IMP_MEST_STT_ID IN (" + arrived + ") THEN IMMM.AMOUNT ELSE 0 END), 0) AS AMOUNT,"
                + " NVL(SUM(CASE WHEN IMME.IMP_MEST_STT_ID = " + imported + " THEN IMMM.AMOUNT ELSE 0 END), 0) AS AMOUNT_2"
                + " FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MEDICINE IMMM ON IMMM.IMP_MEST_ID = IMME.ID JOIN HIS_MEDICINE MEDI ON MEDI.ID = IMMM.MEDICINE_ID"
                + " WHERE " + inOrder + " AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMM.IS_DELETE, 0) = 0"
                + " GROUP BY MEDI.MEDICINE_TYPE_ID, IMME.SUPPLY_ORDER_ID"
                + " UNION ALL"
                + " SELECT MATE.MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, IMME.SUPPLY_ORDER_ID AS YM,"
                + " NVL(SUM(CASE WHEN IMME.IMP_MEST_STT_ID IN (" + arrived + ") THEN IMMA.AMOUNT ELSE 0 END), 0) AS AMOUNT,"
                + " NVL(SUM(CASE WHEN IMME.IMP_MEST_STT_ID = " + imported + " THEN IMMA.AMOUNT ELSE 0 END), 0) AS AMOUNT_2"
                + " FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MATERIAL IMMA ON IMMA.IMP_MEST_ID = IMME.ID JOIN HIS_MATERIAL MATE ON MATE.ID = IMMA.MATERIAL_ID"
                + " WHERE " + inOrder + " AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMA.IS_DELETE, 0) = 0"
                + " GROUP BY MATE.MATERIAL_TYPE_ID, IMME.SUPPLY_ORDER_ID";
            List<HisAnticipateSupplyAmountRow> rows = DAOWorker.SqlDAO.GetSql<HisAnticipateSupplyAmountRow>(sql);
            if (rows == null)
            {
                throw new Exception("Truy van luong nhap theo don dat hang that bai. sql: " + sql);
            }
            return rows;
        }
    }
}
