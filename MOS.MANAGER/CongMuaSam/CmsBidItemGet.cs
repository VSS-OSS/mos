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
    /// Danh muc mat hang trung thau (Tai lieu API v0.3 muc 4.5).
    /// So luong, don gia tren dong thau luu theo don vi co so; quy doi sang don vi nhap cua mat hang (don vi cua quyet dinh).
    /// </summary>
    class CmsBidItemGet : BusinessBase
    {
        internal CmsBidItemGet(CommonParam param)
            : base(param)
        {
        }

        internal bool Validate(CmsBidItemFilter filter, ref string message)
        {
            if (filter == null || (CmsUtil.Clean(filter.BidDecision) == null && CmsUtil.Clean(filter.ContractNumber) == null))
            {
                message = "Cần bidDecision hoặc contractNumber";
                return false;
            }
            return true;
        }

        internal List<CmsBidItemTDO> Get(CmsBidItemFilter filter)
        {
            List<CmsBidLineRaw> rows = new List<CmsBidLineRaw>();
            rows.AddRange(this.GetLines(true, filter));
            rows.AddRange(this.GetLines(false, filter));

            List<CmsBidItemTDO> items = rows.Select(this.Build).ToList();
            // Sap theo so thu tu trong quyet dinh (so), roi ma vat tu HIS, roi ma trung thau
            return items
                .OrderBy(o => o.DecisionLineNo.HasValue ? 0 : 1)
                .ThenBy(o => o.DecisionLineNo)
                .ThenBy(o => o.ItemCode ?? "￿", StringComparer.Ordinal)
                .ThenBy(o => o.HisBidLineCode, StringComparer.Ordinal)
                .Skip(CmsUtil.Offset(filter.Offset))
                .Take(CmsUtil.Limit(filter.MaxResults))
                .ToList();
        }

        private CmsBidItemTDO Build(CmsBidLineRaw o)
        {
            bool isMedicine = o.KIND == CmsUtil.ITEM_KIND_MEDICINE;
            string baseUnit = CmsUtil.Clean(o.BASE_UNIT);
            string impUnit = CmsUtil.Clean(o.IMP_UNIT);

            // r = he so quy doi; mat hang khong khai don vi nhap (hoac trung don vi co so) thi r = 1
            decimal r = 1m;
            string unit = baseUnit;
            if (impUnit != null && o.CONVERT_RATIO.HasValue && o.CONVERT_RATIO.Value > 0 && impUnit != baseUnit)
            {
                r = o.CONVERT_RATIO.Value;
                unit = impUnit;
            }

            decimal amount = o.AMOUNT ?? 0m;
            decimal quantity = (amount + (o.ADJUST_AMOUNT ?? 0m)) / r;
            decimal unitPrice = (o.IMP_PRICE ?? 0m) * r;
            decimal? optional = null;
            if (o.IMP_MORE_RATIO.HasValue && o.IMP_MORE_RATIO.Value > 0)
            {
                optional = amount * o.IMP_MORE_RATIO.Value / r;
            }
            long lineNo;
            string numOrder = CmsUtil.Clean(o.BID_NUM_ORDER);
            long? decisionLineNo = (numOrder != null && long.TryParse(numOrder, out lineNo)) ? (long?)lineNo : null;
            string itemCode = CmsUtil.Clean(o.ITEM_CODE);

            CmsBidItemTDO t = new CmsBidItemTDO();
            t.ItemCode = itemCode;
            t.HisBidLineCode = itemCode == null ? CmsUtil.Clean(o.LINE_CODE) : null;
            t.ItemName = CmsUtil.Clean(o.ITEM_NAME);
            t.ItemGroup = CmsUtil.IsTrue(o.IS_CHEMICAL) ? "HOA_CHAT" : (isMedicine ? "THUOC" : "VTYT");
            t.Unit = unit;
            t.BaseUnit = baseUnit;
            t.ConversionRate = unit != baseUnit ? (decimal?)r : null;
            t.Quantity = Math.Round(quantity, 6);
            t.UnitPrice = Math.Round(unitPrice, 6);
            t.VatRate = CmsUtil.Percent(o.IMP_VAT_RATIO);
            t.Amount = Math.Round(quantity * unitPrice, 6);
            t.OptionalQuantity = optional.HasValue ? (decimal?)Math.Round(optional.Value, 6) : null;
            t.IsAccompanying = false;
            t.Suspended = !CmsUtil.IsTrue(o.LINE_ACTIVE) || !CmsUtil.IsTrue(o.BID_ACTIVE);
            t.SupplierName = CmsUtil.Clean(o.SUPPLIER_NAME);
            t.TaxCode = CmsUtil.RemoveSpaces(o.TAX_CODE);
            t.BidDecision = CmsUtil.Clean(o.BID_NUMBER);
            t.BidDecisionDate = CmsUtil.ToIsoDate(o.VALID_FROM_TIME);
            t.PackageCode = CmsUtil.Clean(o.BID_PACKAGE_CODE);
            t.LotCode = CmsUtil.Clean(o.BATCH_DIVISION_CODE);
            t.DecisionLineNo = decisionLineNo;
            t.BrandName = isMedicine ? CmsUtil.Clean(o.BRAND_NAME) : null;
            t.Manufacturer = CmsUtil.Clean(o.MANUFACTURER_NAME);
            t.CountryOfOrigin = CmsUtil.Clean(o.NATIONAL_NAME);
            t.PackagingSpecification = CmsUtil.Clean(o.PACKING_TYPE_NAME);
            t.RegistrationNumber = CmsUtil.Clean(o.REGISTER_NUMBER);
            if (isMedicine)
            {
                t.ActiveIngredient = CmsUtil.Clean(o.ACTIVE_INGR_NAME);
                t.ActiveIngredientCode = CmsUtil.Clean(o.ACTIVE_INGR_CODE);
                t.Concentration = CmsUtil.Clean(o.CONCENTRA);
                t.DosageForm = CmsUtil.Clean(o.DOSAGE_FORM);
                t.RouteOfAdministration = CmsUtil.Clean(o.USE_FORM);
                t.DrugGroup = CmsUtil.Clean(o.BID_GROUP_CODE);
                t.ShelfLifeMonths = o.MONTH_LIFESPAN;
            }
            else
            {
                t.Specification = CmsUtil.Clean(o.TECHNICAL_SPEC);
                t.Model = CmsUtil.Clean(o.MODEL_CODE);
            }
            return t;
        }

        private List<CmsBidLineRaw> GetLines(bool isMedicine, CmsBidItemFilter filter)
        {
            string lineTable = isMedicine ? "HIS_BID_MEDICINE_TYPE" : "HIS_BID_MATERIAL_TYPE";
            string typeTable = isMedicine ? "HIS_MEDICINE_TYPE" : "HIS_MATERIAL_TYPE";
            string typeIdCol = isMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID";
            string nullStr = "CAST(NULL AS VARCHAR2(4000))";

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT '").Append(isMedicine ? CmsUtil.ITEM_KIND_MEDICINE : CmsUtil.ITEM_KIND_MATERIAL).Append("' AS KIND, ");
            sb.Append("T.").Append(isMedicine ? "MEDICINE_TYPE_CODE" : "MATERIAL_TYPE_CODE").Append(" AS ITEM_CODE, ");
            sb.Append("B.").Append(isMedicine ? "BID_MEDICINE_TYPE_CODE" : "BID_MATERIAL_TYPE_CODE").Append(" AS LINE_CODE, ");
            sb.Append("NVL(B.").Append(isMedicine ? "BID_MEDICINE_TYPE_NAME" : "BID_MATERIAL_TYPE_NAME")
              .Append(", T.").Append(isMedicine ? "MEDICINE_TYPE_NAME" : "MATERIAL_TYPE_NAME").Append(") AS ITEM_NAME, ");
            sb.Append("CAST(NVL(T.IS_CHEMICAL_SUBSTANCE,0) AS NUMBER(18,0)) AS IS_CHEMICAL, ");
            sb.Append("BU.SERVICE_UNIT_NAME AS BASE_UNIT, IU.SERVICE_UNIT_NAME AS IMP_UNIT, ");
            sb.Append("CAST(T.IMP_UNIT_CONVERT_RATIO AS NUMBER(30,6)) AS CONVERT_RATIO, ");
            sb.Append("CAST(B.AMOUNT AS NUMBER(30,6)) AS AMOUNT, CAST(B.ADJUST_AMOUNT AS NUMBER(30,6)) AS ADJUST_AMOUNT, ");
            sb.Append("CAST(B.IMP_PRICE AS NUMBER(30,6)) AS IMP_PRICE, CAST(B.IMP_VAT_RATIO AS NUMBER(30,6)) AS IMP_VAT_RATIO, ");
            sb.Append("CAST(B.IMP_MORE_RATIO AS NUMBER(30,6)) AS IMP_MORE_RATIO, ");
            sb.Append("CAST(NVL(B.IS_ACTIVE,0) AS NUMBER(18,0)) AS LINE_ACTIVE, CAST(NVL(BID.IS_ACTIVE,0) AS NUMBER(18,0)) AS BID_ACTIVE, ");
            sb.Append("SU.SUPPLIER_NAME AS SUPPLIER_NAME, SU.TAX_CODE AS TAX_CODE, BID.BID_NUMBER AS BID_NUMBER, ");
            sb.Append("CAST(BID.VALID_FROM_TIME AS NUMBER(18,0)) AS VALID_FROM_TIME, ");
            sb.Append("B.BID_PACKAGE_CODE AS BID_PACKAGE_CODE, B.BATCH_DIVISION_CODE AS BATCH_DIVISION_CODE, B.BID_NUM_ORDER AS BID_NUM_ORDER, ");
            sb.Append("MA.MANUFACTURER_NAME AS MANUFACTURER_NAME, B.NATIONAL_NAME AS NATIONAL_NAME, B.CONCENTRA AS CONCENTRA, ");
            if (isMedicine)
            {
                sb.Append("T.MEDICINE_TYPE_PROPRIETARY_NAME AS BRAND_NAME, ");
                sb.Append("B.ACTIVE_INGR_BHYT_NAME AS ACTIVE_INGR_NAME, T.ACTIVE_INGR_BHYT_CODE AS ACTIVE_INGR_CODE, ");
                sb.Append("B.DOSAGE_FORM AS DOSAGE_FORM, UF.MEDICINE_USE_FORM_NAME AS USE_FORM, ");
                sb.Append("B.PACKING_TYPE_NAME AS PACKING_TYPE_NAME, B.MEDICINE_REGISTER_NUMBER AS REGISTER_NUMBER, ");
                sb.Append("B.BID_GROUP_CODE AS BID_GROUP_CODE, CAST(B.MONTH_LIFESPAN AS NUMBER(18,0)) AS MONTH_LIFESPAN, ");
                sb.Append(nullStr).Append(" AS TECHNICAL_SPEC, ").Append(nullStr).Append(" AS MODEL_CODE ");
            }
            else
            {
                // Dong thau vat tu khong luu cac thong tin nay: lay theo danh muc vat tu
                sb.Append(nullStr).Append(" AS BRAND_NAME, ").Append(nullStr).Append(" AS ACTIVE_INGR_NAME, ").Append(nullStr).Append(" AS ACTIVE_INGR_CODE, ");
                sb.Append(nullStr).Append(" AS DOSAGE_FORM, ").Append(nullStr).Append(" AS USE_FORM, ");
                sb.Append("T.PACKING_TYPE_NAME AS PACKING_TYPE_NAME, T.REGISTER_NUMBER AS REGISTER_NUMBER, ");
                sb.Append("B.BID_GROUP_CODE AS BID_GROUP_CODE, CAST(B.MONTH_LIFESPAN AS NUMBER(18,0)) AS MONTH_LIFESPAN, ");
                sb.Append("T.TECHNICAL_SPEC AS TECHNICAL_SPEC, T.MODEL_CODE AS MODEL_CODE ");
            }
            sb.Append("FROM ").Append(lineTable).Append(" B ");
            sb.Append("JOIN HIS_BID BID ON BID.ID = B.BID_ID ");
            sb.Append("LEFT JOIN ").Append(typeTable).Append(" T ON T.ID = B.").Append(typeIdCol).Append(" ");
            sb.Append("LEFT JOIN HIS_SERVICE_UNIT BU ON BU.ID = T.TDL_SERVICE_UNIT_ID ");
            sb.Append("LEFT JOIN HIS_SERVICE_UNIT IU ON IU.ID = T.IMP_UNIT_ID ");
            sb.Append("LEFT JOIN HIS_SUPPLIER SU ON SU.ID = B.SUPPLIER_ID ");
            sb.Append("LEFT JOIN HIS_MANUFACTURER MA ON MA.ID = B.MANUFACTURER_ID ");
            if (isMedicine) sb.Append("LEFT JOIN HIS_MEDICINE_USE_FORM UF ON UF.ID = B.MEDICINE_USE_FORM_ID ");
            sb.Append("WHERE NVL(B.IS_DELETE,0) = 0 AND NVL(BID.IS_DELETE,0) = 0");

            string bidDecision = CmsUtil.Clean(filter.BidDecision);
            if (bidDecision != null)
            {
                sb.Append(" AND UPPER(TRIM(BID.BID_NUMBER)) = ").Append(CmsUtil.P(ps, bidDecision.ToUpper()));
            }
            string contractNumber = CmsUtil.Clean(filter.ContractNumber);
            if (contractNumber != null)
            {
                string mapTable = isMedicine ? "HIS_MEDI_CONTRACT_METY" : "HIS_MEDI_CONTRACT_MATY";
                string mapCol = isMedicine ? "BID_MEDICINE_TYPE_ID" : "BID_MATERIAL_TYPE_ID";
                sb.Append(" AND B.ID IN (SELECT C.").Append(mapCol).Append(" FROM ").Append(mapTable)
                  .Append(" C JOIN HIS_MEDICAL_CONTRACT MC ON MC.ID = C.MEDICAL_CONTRACT_ID")
                  .Append(" WHERE NVL(C.IS_DELETE,0) = 0 AND NVL(MC.IS_DELETE,0) = 0 AND MC.MEDICAL_CONTRACT_CODE = ")
                  .Append(CmsUtil.P(ps, contractNumber)).Append(")");
            }
            string taxCode = CmsUtil.RemoveSpaces(filter.TaxCode);
            if (taxCode != null)
            {
                sb.Append(" AND REPLACE(SU.TAX_CODE, ' ', '') = ").Append(CmsUtil.P(ps, taxCode));
            }

            return DAOWorker.SqlDAO.GetSql<CmsBidLineRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsBidLineRaw>();
        }
    }
}
