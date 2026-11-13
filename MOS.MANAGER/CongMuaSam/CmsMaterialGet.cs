using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Danh muc thuoc, vat tu, hoa chat (Tai lieu API v0.3 muc 4.3).
    /// Gop danh muc thuoc va vat tu (UNION ALL), chi lay mat hang (IS_LEAF = 1), sap theo ten roi ma.
    /// </summary>
    class CmsMaterialGet : BusinessBase
    {
        internal CmsMaterialGet(CommonParam param)
            : base(param)
        {
        }

        internal bool Validate(CmsMaterialFilter filter, ref string message)
        {
            if (filter == null) return true;
            string itemType = CmsUtil.Clean(filter.ItemType);
            if (itemType != null && !IsItemType(itemType))
            {
                message = "itemType chỉ nhận Thuoc, VatTu hoặc HoaChat";
                return false;
            }
            long tmp; DateTime d;
            if (CmsUtil.Clean(filter.UpdatedFrom) != null && !CmsUtil.TryParseDate(filter.UpdatedFrom, out tmp, out d))
            {
                message = "updatedFrom sai định dạng ngày (yyyy-MM-dd)";
                return false;
            }
            return true;
        }

        private static bool IsItemType(string s)
        {
            return s.Equals("Thuoc", StringComparison.OrdinalIgnoreCase)
                || s.Equals("VatTu", StringComparison.OrdinalIgnoreCase)
                || s.Equals("HoaChat", StringComparison.OrdinalIgnoreCase);
        }

        internal List<CmsMaterialTDO> Get(CmsMaterialFilter filter)
        {
            if (filter == null) filter = new CmsMaterialFilter();
            string itemType = CmsUtil.Clean(filter.ItemType);
            bool medicine = itemType == null || !itemType.Equals("VatTu", StringComparison.OrdinalIgnoreCase);
            bool material = itemType == null || !itemType.Equals("Thuoc", StringComparison.OrdinalIgnoreCase);

            List<object> ps = new List<object>();
            List<string> branches = new List<string>();
            if (medicine) branches.Add(this.Branch(true, filter, itemType, ps));
            if (material) branches.Add(this.Branch(false, filter, itemType, ps));

            string ordered = "SELECT * FROM (" + String.Join(" UNION ALL ", branches) + ") ORDER BY UPPER(ITEM_NAME), ITEM_CODE";
            string sql = CmsUtil.Page(ordered, ps, CmsUtil.Offset(filter.Offset), CmsUtil.Limit(filter.MaxResults));

            List<CmsMaterialRaw> rows = DAOWorker.SqlDAO.GetSql<CmsMaterialRaw>(sql, ps.ToArray()) ?? new List<CmsMaterialRaw>();
            return rows.Select(o => new CmsMaterialTDO
            {
                ItemCode = o.ITEM_CODE,
                ItemName = o.ITEM_NAME,
                ItemType = CmsUtil.IsTrue(o.IS_CHEMICAL) ? "HoaChat" : (o.KIND == CmsUtil.ITEM_KIND_MEDICINE ? "Thuoc" : "VatTu"),
                Unit = CmsUtil.Clean(o.UNIT_NAME),
                ActiveIngredient = CmsUtil.Clean(o.ACTIVE_INGR),
                Concentration = CmsUtil.Clean(o.CONCENTRA),
                DosageForm = CmsUtil.Clean(o.DOSAGE_FORM),
                RouteOfAdministration = CmsUtil.Clean(o.USE_FORM),
                RegistrationNumber = CmsUtil.Clean(o.REGISTER_NUMBER),
                ManufacturerName = CmsUtil.Clean(o.MANUFACTURER_NAME),
                CountryName = CmsUtil.Clean(o.NATIONAL_NAME),
                Packing = CmsUtil.Clean(o.PACKING_TYPE_NAME),
                GroupName = CmsUtil.Clean(o.PARENT_NAME),
                Active = CmsUtil.IsTrue(o.IS_ACTIVE),
                UpdatedAt = CmsUtil.ToIso(o.MODIFY_TIME),
                IsStopImport = CmsUtil.IsTrue(o.IS_STOP_IMP),
                HisItemKind = o.KIND
            }).ToList();
        }

        /// <summary>
        /// Cau SELECT cho 1 danh muc. Tham so bind theo vi tri: phai them vao ps dung thu tu xuat hien trong cau lenh.
        /// </summary>
        private string Branch(bool isMedicine, CmsMaterialFilter filter, string itemType, List<object> ps)
        {
            string table = isMedicine ? "HIS_MEDICINE_TYPE" : "HIS_MATERIAL_TYPE";
            string codeCol = isMedicine ? "MEDICINE_TYPE_CODE" : "MATERIAL_TYPE_CODE";
            string nameCol = isMedicine ? "MEDICINE_TYPE_NAME" : "MATERIAL_TYPE_NAME";
            string nullStr = "CAST(NULL AS VARCHAR2(4000))";

            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT '").Append(isMedicine ? CmsUtil.ITEM_KIND_MEDICINE : CmsUtil.ITEM_KIND_MATERIAL).Append("' AS KIND, ");
            sb.Append("CAST(T.ID AS NUMBER(18,0)) AS ID, T.").Append(codeCol).Append(" AS ITEM_CODE, T.").Append(nameCol).Append(" AS ITEM_NAME, ");
            sb.Append("CAST(U.SERVICE_UNIT_NAME AS VARCHAR2(4000)) AS UNIT_NAME, ");
            if (isMedicine)
            {
                sb.Append("CAST(T.ACTIVE_INGR_BHYT_NAME AS VARCHAR2(4000)) AS ACTIVE_INGR, ");
                sb.Append("CAST(T.CONCENTRA AS VARCHAR2(4000)) AS CONCENTRA, ");
                sb.Append("CAST(T.DOSAGE_FORM AS VARCHAR2(4000)) AS DOSAGE_FORM, ");
                sb.Append("CAST(UF.MEDICINE_USE_FORM_NAME AS VARCHAR2(4000)) AS USE_FORM, ");
            }
            else
            {
                sb.Append(nullStr).Append(" AS ACTIVE_INGR, ");
                sb.Append("CAST(T.CONCENTRA AS VARCHAR2(4000)) AS CONCENTRA, ");
                sb.Append(nullStr).Append(" AS DOSAGE_FORM, ");
                sb.Append(nullStr).Append(" AS USE_FORM, ");
            }
            sb.Append("CAST(T.REGISTER_NUMBER AS VARCHAR2(4000)) AS REGISTER_NUMBER, ");
            sb.Append("CAST(MA.MANUFACTURER_NAME AS VARCHAR2(4000)) AS MANUFACTURER_NAME, ");
            sb.Append("CAST(T.NATIONAL_NAME AS VARCHAR2(4000)) AS NATIONAL_NAME, ");
            sb.Append("CAST(T.PACKING_TYPE_NAME AS VARCHAR2(4000)) AS PACKING_TYPE_NAME, ");
            sb.Append("CAST(P.").Append(nameCol).Append(" AS VARCHAR2(4000)) AS PARENT_NAME, ");
            sb.Append("CAST(NVL(T.IS_ACTIVE,0) AS NUMBER(18,0)) AS IS_ACTIVE, ");
            sb.Append("CAST(NVL(T.IS_STOP_IMP,0) AS NUMBER(18,0)) AS IS_STOP_IMP, ");
            sb.Append("CAST(NVL(T.IS_CHEMICAL_SUBSTANCE,0) AS NUMBER(18,0)) AS IS_CHEMICAL, ");
            sb.Append("CAST(T.MODIFY_TIME AS NUMBER(18,0)) AS MODIFY_TIME ");
            sb.Append("FROM ").Append(table).Append(" T ");
            sb.Append("LEFT JOIN HIS_SERVICE_UNIT U ON U.ID = T.TDL_SERVICE_UNIT_ID ");
            if (isMedicine) sb.Append("LEFT JOIN HIS_MEDICINE_USE_FORM UF ON UF.ID = T.MEDICINE_USE_FORM_ID ");
            sb.Append("LEFT JOIN HIS_MANUFACTURER MA ON MA.ID = T.MANUFACTURER_ID ");
            sb.Append("LEFT JOIN ").Append(table).Append(" P ON P.ID = T.PARENT_ID ");
            sb.Append("WHERE NVL(T.IS_DELETE,0) = 0 AND NVL(T.IS_LEAF,0) = 1");

            if (filter.ActiveOnly != false)
            {
                sb.Append(" AND T.IS_ACTIVE = 1");
            }
            if (itemType != null)
            {
                bool chemical = itemType.Equals("HoaChat", StringComparison.OrdinalIgnoreCase);
                sb.Append(chemical ? " AND NVL(T.IS_CHEMICAL_SUBSTANCE,0) = 1" : " AND NVL(T.IS_CHEMICAL_SUBSTANCE,0) <> 1");
            }
            string keyword = CmsUtil.Clean(filter.Keyword);
            if (keyword != null)
            {
                string k = "%" + keyword.ToUpper() + "%";
                sb.Append(" AND (UPPER(T.").Append(codeCol).Append(") LIKE ").Append(CmsUtil.P(ps, k));
                sb.Append(" OR UPPER(T.").Append(nameCol).Append(") LIKE ").Append(CmsUtil.P(ps, k));
                if (isMedicine)
                {
                    sb.Append(" OR UPPER(T.ACTIVE_INGR_BHYT_NAME) LIKE ").Append(CmsUtil.P(ps, k));
                }
                sb.Append(")");
            }
            string warehouseCode = CmsUtil.Clean(filter.WarehouseCode);
            if (warehouseCode != null)
            {
                string mapTable = isMedicine ? "HIS_MEDI_STOCK_METY" : "HIS_MEDI_STOCK_MATY";
                string mapCol = isMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID";
                sb.Append(" AND T.ID IN (SELECT X.").Append(mapCol).Append(" FROM ").Append(mapTable)
                  .Append(" X JOIN HIS_MEDI_STOCK MS ON MS.ID = X.MEDI_STOCK_ID WHERE NVL(X.IS_DELETE,0) = 0 AND MS.MEDI_STOCK_CODE = ")
                  .Append(CmsUtil.P(ps, warehouseCode)).Append(")");
            }
            long from; DateTime d;
            if (CmsUtil.TryParseDate(filter.UpdatedFrom, out from, out d))
            {
                sb.Append(" AND T.MODIFY_TIME >= ").Append(CmsUtil.P(ps, from));
            }
            if (filter.ItemCodes != null && filter.ItemCodes.Count > 0)
            {
                sb.Append(" AND ").Append(CmsUtil.InStr(ps, "T." + codeCol, filter.ItemCodes.Select(CmsUtil.Clean).Where(o => o != null)));
            }
            return sb.ToString();
        }
    }
}
