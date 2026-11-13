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
    /// Phieu nhap tu nha cung cap va phieu xuat tra nha cung cap (Tai lieu API v0.3 muc 4.4).
    /// </summary>
    class CmsReceiptGet : BusinessBase
    {
        internal const string TYPE_IMPORT = "Import";
        internal const string TYPE_RETURN = "Return";

        private long? fromTime;
        private long? toTime;

        internal CmsReceiptGet(CommonParam param)
            : base(param)
        {
        }

        internal bool Validate(CmsReceiptFilter filter, ref string message)
        {
            if (filter == null) filter = new CmsReceiptFilter();
            string type = CmsUtil.Clean(filter.ReceiptType);
            if (type != null && !type.Equals(TYPE_IMPORT, StringComparison.OrdinalIgnoreCase) && !type.Equals(TYPE_RETURN, StringComparison.OrdinalIgnoreCase))
            {
                message = "receiptType chỉ nhận Import hoặc Return";
                return false;
            }

            bool hasFrom = CmsUtil.Clean(filter.FromDate) != null;
            bool hasTo = CmsUtil.Clean(filter.ToDate) != null;
            if (hasFrom != hasTo)
            {
                message = "fromDate và toDate phải gửi cùng nhau";
                return false;
            }
            if (hasFrom)
            {
                long f, t; DateTime fd, td;
                if (!CmsUtil.TryParseDate(filter.FromDate, out f, out fd) || !CmsUtil.TryParseDate(filter.ToDate, out t, out td))
                {
                    message = "fromDate, toDate sai định dạng ngày (yyyy-MM-dd)";
                    return false;
                }
                if (td < fd)
                {
                    message = "toDate phải lớn hơn hoặc bằng fromDate";
                    return false;
                }
                if ((td - fd).TotalDays + 1 > CmsUtil.MAX_RECEIPT_DAYS)
                {
                    message = "Khoảng fromDate - toDate tối đa " + CmsUtil.MAX_RECEIPT_DAYS + " ngày, vui lòng thu hẹp khoảng ngày";
                    return false;
                }
                this.fromTime = f;
                this.toTime = CmsUtil.DayEnd(td);
            }

            if (CmsUtil.Clean(filter.WarehouseCode) == null && CmsUtil.Clean(filter.ReceiptNumber) == null
                && CmsUtil.Clean(filter.ReceiptSubCode) == null && !hasFrom)
            {
                message = "Cần ít nhất một điều kiện: warehouseCode, receiptNumber, receiptSubCode hoặc fromDate + toDate";
                return false;
            }
            return true;
        }

        /// <summary>Tra null khi qua 500 phieu (message da gan).</summary>
        internal List<CmsReceiptTDO> Get(CmsReceiptFilter filter, ref string message)
        {
            string type = CmsUtil.Clean(filter.ReceiptType);
            bool getImport = type == null || type.Equals(TYPE_IMPORT, StringComparison.OrdinalIgnoreCase);
            bool getReturn = type == null || type.Equals(TYPE_RETURN, StringComparison.OrdinalIgnoreCase);

            List<CmsReceiptRaw> imports = getImport ? this.GetHeaders(true, filter) : new List<CmsReceiptRaw>();
            List<CmsReceiptRaw> returns = getReturn ? this.GetHeaders(false, filter) : new List<CmsReceiptRaw>();
            if (imports.Count + returns.Count > CmsUtil.MAX_ROWS)
            {
                message = "Kết quả vượt quá " + CmsUtil.MAX_ROWS + " phiếu, vui lòng thu hẹp khoảng ngày hoặc thêm điều kiện lọc";
                return null;
            }

            List<CmsReceiptTDO> result = new List<CmsReceiptTDO>();
            result.AddRange(this.Build(true, imports));
            result.AddRange(this.Build(false, returns));
            return result.OrderBy(o => o.ReceiptDate).ThenBy(o => o.ReceiptNumber).ToList();
        }

        private List<CmsReceiptRaw> GetHeaders(bool isImport, CmsReceiptFilter filter)
        {
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            string dateExpr;
            if (isImport)
            {
                dateExpr = "NVL(H.IMP_TIME, NVL(H.APPROVAL_TIME, H.CREATE_TIME))";
                sb.Append("SELECT CAST(H.ID AS NUMBER(18,0)) AS ID, H.IMP_MEST_CODE AS CODE, H.IMP_MEST_SUB_CODE AS SUB_CODE, ");
                sb.Append("CAST(H.IMP_MEST_STT_ID AS NUMBER(18,0)) AS STT_ID, CAST(H.IMP_TIME AS NUMBER(18,0)) AS DONE_TIME, ");
                sb.Append("CAST(H.APPROVAL_TIME AS NUMBER(18,0)) AS APPROVAL_TIME, ");
                sb.Append("H.RECEIVER_USERNAME AS RECEIVER_USERNAME, CAST(H.DISCOUNT AS NUMBER(30,6)) AS DISCOUNT, ");
                sb.Append("MC.MEDICAL_CONTRACT_CODE AS CONTRACT_CODE, H.DELIVERER AS DELIVERER, H.INVOICE_SYMBOL AS INVOICE_SYMBOL, ");
                sb.Append("H.DOCUMENT_NUMBER AS DOCUMENT_NUMBER, CAST(H.DOCUMENT_DATE AS NUMBER(18,0)) AS DOCUMENT_DATE, ");
                sb.Append("CAST(H.DOCUMENT_PRICE AS NUMBER(30,6)) AS DOCUMENT_PRICE, CAST(H.DOCUMENT_VAT_PRICE AS NUMBER(30,6)) AS DOCUMENT_VAT_PRICE, ");
                sb.Append("CAST(NULL AS VARCHAR2(100)) AS PARENT_CODE, ");
            }
            else
            {
                dateExpr = "NVL(H.LAST_EXP_TIME, NVL(H.LAST_APPROVAL_TIME, H.CREATE_TIME))";
                sb.Append("SELECT CAST(H.ID AS NUMBER(18,0)) AS ID, H.EXP_MEST_CODE AS CODE, CAST(NULL AS VARCHAR2(100)) AS SUB_CODE, ");
                sb.Append("CAST(H.EXP_MEST_STT_ID AS NUMBER(18,0)) AS STT_ID, CAST(H.LAST_EXP_TIME AS NUMBER(18,0)) AS DONE_TIME, ");
                sb.Append("CAST(H.LAST_APPROVAL_TIME AS NUMBER(18,0)) AS APPROVAL_TIME, ");
                sb.Append("CAST(NULL AS VARCHAR2(100)) AS RECEIVER_USERNAME, CAST(NULL AS NUMBER(30,6)) AS DISCOUNT, ");
                sb.Append("MC.MEDICAL_CONTRACT_CODE AS CONTRACT_CODE, H.RECIPIENT AS DELIVERER, CAST(NULL AS VARCHAR2(100)) AS INVOICE_SYMBOL, ");
                sb.Append("CAST(NULL AS VARCHAR2(100)) AS DOCUMENT_NUMBER, CAST(NULL AS NUMBER(18,0)) AS DOCUMENT_DATE, ");
                sb.Append("CAST(NULL AS NUMBER(30,6)) AS DOCUMENT_PRICE, CAST(NULL AS NUMBER(30,6)) AS DOCUMENT_VAT_PRICE, ");
                sb.Append("H.TDL_MANU_IMP_MEST_CODE AS PARENT_CODE, ");
            }
            sb.Append("CAST(H.CREATE_TIME AS NUMBER(18,0)) AS CREATE_TIME, CAST(H.MODIFY_TIME AS NUMBER(18,0)) AS MODIFY_TIME, ");
            sb.Append("MS.MEDI_STOCK_CODE AS MEDI_STOCK_CODE, MS.MEDI_STOCK_NAME AS MEDI_STOCK_NAME, ");
            sb.Append("NVL(H.REQ_LOGINNAME, H.CREATOR) AS REQ_LOGINNAME, H.REQ_USERNAME AS REQ_USERNAME, ");
            sb.Append("SU.ADDRESS AS ADDRESS, SU.TAX_CODE AS TAX_CODE, H.DESCRIPTION AS DESCRIPTION ");

            if (isImport)
            {
                sb.Append("FROM HIS_IMP_MEST H ");
                sb.Append("LEFT JOIN HIS_MEDICAL_CONTRACT MC ON MC.ID = H.MEDICAL_CONTRACT_ID ");
            }
            else
            {
                sb.Append("FROM HIS_EXP_MEST H ");
                sb.Append("LEFT JOIN HIS_IMP_MEST PI ON PI.ID = H.MANU_IMP_MEST_ID ");
                sb.Append("LEFT JOIN HIS_MEDICAL_CONTRACT MC ON MC.ID = PI.MEDICAL_CONTRACT_ID ");
            }
            sb.Append("JOIN HIS_MEDI_STOCK MS ON MS.ID = H.MEDI_STOCK_ID ");
            sb.Append("LEFT JOIN HIS_SUPPLIER SU ON SU.ID = H.SUPPLIER_ID ");
            sb.Append("WHERE NVL(H.IS_DELETE,0) = 0");

            if (isImport)
            {
                sb.Append(" AND H.IMP_MEST_TYPE_ID = ").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC));
                sb.Append(" AND H.IMP_MEST_STT_ID IN (").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__REQUEST))
                  .Append(",").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__APPROVAL))
                  .Append(",").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT)).Append(")");
            }
            else
            {
                sb.Append(" AND H.EXP_MEST_TYPE_ID = ").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__TNCC));
                sb.Append(" AND H.EXP_MEST_STT_ID IN (").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST))
                  .Append(",").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE))
                  .Append(",").Append(CmsUtil.P(ps, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)).Append(")");
            }

            string warehouseCode = CmsUtil.Clean(filter.WarehouseCode);
            if (warehouseCode != null)
            {
                sb.Append(" AND MS.MEDI_STOCK_CODE = ").Append(CmsUtil.P(ps, warehouseCode));
            }
            string receiptNumber = CmsUtil.Clean(filter.ReceiptNumber);
            if (receiptNumber != null)
            {
                sb.Append(" AND UPPER(TRIM(H.").Append(isImport ? "IMP_MEST_CODE" : "EXP_MEST_CODE").Append(")) = ").Append(CmsUtil.P(ps, receiptNumber.ToUpper()));
            }
            string subCode = CmsUtil.Clean(filter.ReceiptSubCode);
            if (subCode != null)
            {
                sb.Append(" AND UPPER(TRIM(H.").Append(isImport ? "IMP_MEST_SUB_CODE" : "EXP_MEST_SUB_CODE").Append(")) = ").Append(CmsUtil.P(ps, subCode.ToUpper()));
            }
            if (this.fromTime.HasValue)
            {
                sb.Append(" AND ").Append(dateExpr).Append(" >= ").Append(CmsUtil.P(ps, this.fromTime.Value));
                sb.Append(" AND ").Append(dateExpr).Append(" <= ").Append(CmsUtil.P(ps, this.toTime.Value));
            }
            // Lay toi da 501 de biet da vuot gioi han
            sb.Append(" AND ROWNUM <= ").Append(CmsUtil.P(ps, CmsUtil.MAX_ROWS + 1));

            return DAOWorker.SqlDAO.GetSql<CmsReceiptRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsReceiptRaw>();
        }

        private List<CmsReceiptTDO> Build(bool isImport, List<CmsReceiptRaw> headers)
        {
            List<CmsReceiptTDO> result = new List<CmsReceiptTDO>();
            if (headers == null || headers.Count == 0) return result;

            List<long> ids = headers.Where(o => o.ID.HasValue).Select(o => o.ID.Value).ToList();
            List<CmsReceiptLineRaw> lines = new List<CmsReceiptLineRaw>();
            lines.AddRange(this.GetLines(isImport, true, ids));
            lines.AddRange(this.GetLines(isImport, false, ids));
            Dictionary<long, List<CmsReceiptLineRaw>> linesById = lines.Where(o => o.PARENT_ID.HasValue)
                .GroupBy(o => o.PARENT_ID.Value).ToDictionary(g => g.Key, g => g.ToList());

            List<string> complimentary = HisCongMuaSamCFG.COMPLIMENTARY_IMP_SOURCE_CODES;

            foreach (CmsReceiptRaw h in headers)
            {
                List<CmsReceiptLineRaw> ls;
                // Phieu chi co dong mau: khong tra (Cong mua sam khong quan ly mau)
                if (!h.ID.HasValue || !linesById.TryGetValue(h.ID.Value, out ls) || ls.Count == 0) continue;

                List<CmsReceiptLineTDO> materials = ls.Select(l => this.BuildLine(l, complimentary)).ToList();

                decimal total = materials.Sum(o => o.ActualQuantity * o.UnitPrice);
                decimal vat = materials.Sum(o => o.ActualQuantity * o.UnitPrice * o.VatRate / 100m);
                List<string> bids = ls.Select(o => CmsUtil.Clean(o.BID_NUMBER)).Where(o => o != null).Distinct().ToList();

                long? lastModified = new long?[] { h.MODIFY_TIME }
                    .Concat(ls.Select(o => o.LINE_MODIFY_TIME))
                    .Concat(ls.Select(o => o.LOT_MODIFY_TIME))
                    .Where(o => o.HasValue).DefaultIfEmpty(null).Max();

                CmsReceiptTDO r = new CmsReceiptTDO();
                r.ReceiptType = isImport ? TYPE_IMPORT : TYPE_RETURN;
                r.ReceiptNumber = h.CODE;
                r.ParentReceiptNumber = isImport ? null : CmsUtil.Clean(h.PARENT_CODE);
                r.HisStatus = HisStatus(isImport, h.STT_ID);
                r.ReceiptDate = CmsUtil.ToIso(h.DONE_TIME ?? h.APPROVAL_TIME ?? h.CREATE_TIME);
                r.ImportedAt = isImport ? CmsUtil.ToIso(h.DONE_TIME) : null;
                r.WarehouseCode = h.MEDI_STOCK_CODE;
                r.WarehouseName = h.MEDI_STOCK_NAME;
                r.CreatedByCode = CmsUtil.Clean(h.REQ_LOGINNAME);
                r.CreatedByName = CmsUtil.Clean(h.REQ_USERNAME);
                r.LastModifiedAt = CmsUtil.ToIso(lastModified);
                r.ReceiptSubCode = CmsUtil.Clean(h.SUB_CODE);
                r.BuyerName = CmsUtil.Clean(h.RECEIVER_USERNAME);
                r.DiscountAmount = h.DISCOUNT;
                r.SupplierAddress = CmsUtil.Clean(h.ADDRESS);
                r.TaxCode = CmsUtil.RemoveSpaces(h.TAX_CODE);
                // Mot phieu mot quyet dinh: phieu cu co nhieu quyet dinh -> lay theo dong dau, cac dong mang so rieng
                r.BidDecision = bids.Count > 0 ? (CmsUtil.Clean(ls[0].BID_NUMBER) ?? bids[0]) : null;
                r.ContractNumber = CmsUtil.Clean(h.CONTRACT_CODE);
                r.DelivererName = CmsUtil.Clean(h.DELIVERER);
                r.InvoiceSeries = CmsUtil.Clean(h.INVOICE_SYMBOL);
                r.InvoiceNumber = CmsUtil.Clean(h.DOCUMENT_NUMBER);
                r.InvoiceDate = CmsUtil.ToIsoDate(h.DOCUMENT_DATE);
                r.TotalAmount = total;
                r.VatAmount = h.DOCUMENT_VAT_PRICE ?? vat;
                r.TotalAmountAfterVAT = h.DOCUMENT_PRICE ?? (total + vat);
                r.Notes = CmsUtil.Clean(h.DESCRIPTION);
                r.Materials = materials;
                result.Add(r);
            }
            return result;
        }

        private CmsReceiptLineTDO BuildLine(CmsReceiptLineRaw l, List<string> complimentary)
        {
            decimal price = l.PRICE ?? 0m;
            decimal vatRate = CmsUtil.Percent(l.VAT_RATIO);
            bool hasConvert = l.CONVERT_RATIO.HasValue && l.CONVERT_RATIO.Value > 0 && CmsUtil.Clean(l.IMP_UNIT_NAME) != null;
            return new CmsReceiptLineTDO
            {
                ItemCode = l.ITEM_CODE,
                ItemName = l.ITEM_NAME,
                Unit = CmsUtil.Clean(l.UNIT_NAME),
                ConversionRate = hasConvert ? l.CONVERT_RATIO : null,
                ImportUnit = hasConvert ? CmsUtil.Clean(l.IMP_UNIT_NAME) : null,
                ActualQuantity = l.AMOUNT ?? 0m,
                UnitPrice = price,
                VatRate = vatRate,
                UnitPriceAfterVat = price * (1m + vatRate / 100m),
                BidDecision = CmsUtil.Clean(l.BID_NUMBER),
                ContractNumber = CmsUtil.Clean(l.CONTRACT_CODE),
                BatchNumber = CmsUtil.Clean(l.PACKAGE_NUMBER),
                ExpiryDate = CmsUtil.ToIsoDate(l.EXPIRED_DATE),
                SerialNumber = CmsUtil.Clean(l.SERIAL_NUMBER),
                AccountCode = CmsUtil.Clean(l.RECORDING_TRANSACTION),
                ManufacturerName = CmsUtil.Clean(l.MANUFACTURER_NAME),
                CountryName = CmsUtil.Clean(l.NATIONAL_NAME),
                RegistrationNumber = CmsUtil.Clean(l.REGISTER_NUMBER),
                Concentration = CmsUtil.Clean(l.CONCENTRA),
                IsComplimentary = l.IMP_SOURCE_CODE != null && complimentary.Contains(l.IMP_SOURCE_CODE),
                HisItemKind = l.KIND
            };
        }

        private static string HisStatus(bool isImport, long? sttId)
        {
            if (!sttId.HasValue) return null;
            if (isImport)
            {
                if (sttId.Value == IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT) return "IMPORTED";
                if (sttId.Value == IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__APPROVAL) return "APPROVAL";
                return "REQUEST";
            }
            if (sttId.Value == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE) return "EXPORTED";
            if (sttId.Value == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE) return "APPROVAL";
            return "REQUEST";
        }

        /// <summary>Dong thuoc hoac vat tu cua cac phieu, kem thong tin lo.</summary>
        private List<CmsReceiptLineRaw> GetLines(bool isImport, bool isMedicine, List<long> parentIds)
        {
            if (parentIds == null || parentIds.Count == 0) return new List<CmsReceiptLineRaw>();
            string lineTable = (isImport ? "HIS_IMP_MEST_" : "HIS_EXP_MEST_") + (isMedicine ? "MEDICINE" : "MATERIAL");
            string parentCol = isImport ? "IMP_MEST_ID" : "EXP_MEST_ID";
            string lotTable = isMedicine ? "HIS_MEDICINE" : "HIS_MATERIAL";
            string lotIdCol = isMedicine ? "MEDICINE_ID" : "MATERIAL_ID";
            string typeTable = isMedicine ? "HIS_MEDICINE_TYPE" : "HIS_MATERIAL_TYPE";
            string typeIdCol = isMedicine ? "MEDICINE_TYPE_ID" : "MATERIAL_TYPE_ID";
            string codeCol = isMedicine ? "MEDICINE_TYPE_CODE" : "MATERIAL_TYPE_CODE";
            string nameCol = isMedicine ? "MEDICINE_TYPE_NAME" : "MATERIAL_TYPE_NAME";
            string regCol = isMedicine ? "MEDICINE_REGISTER_NUMBER" : "MATERIAL_REGISTER_NUMBER";

            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(L.").Append(parentCol).Append(" AS NUMBER(18,0)) AS PARENT_ID, ");
            sb.Append("'").Append(isMedicine ? CmsUtil.ITEM_KIND_MEDICINE : CmsUtil.ITEM_KIND_MATERIAL).Append("' AS KIND, ");
            sb.Append("T.").Append(codeCol).Append(" AS ITEM_CODE, T.").Append(nameCol).Append(" AS ITEM_NAME, U.SERVICE_UNIT_NAME AS UNIT_NAME, ");
            sb.Append("CAST(L.AMOUNT AS NUMBER(30,6)) AS AMOUNT, ");
            // Phieu nhap: gia tren dong (= gia nhap lo). Phieu tra: man hinh khong nhap gia -> gia nhap lo.
            if (isImport)
            {
                sb.Append("CAST(NVL(L.PRICE, M.IMP_PRICE) AS NUMBER(30,6)) AS PRICE, ");
                sb.Append("CAST(NVL(L.VAT_RATIO, M.IMP_VAT_RATIO) AS NUMBER(30,6)) AS VAT_RATIO, ");
            }
            else
            {
                sb.Append("CAST(M.IMP_PRICE AS NUMBER(30,6)) AS PRICE, ");
                sb.Append("CAST(M.IMP_VAT_RATIO AS NUMBER(30,6)) AS VAT_RATIO, ");
            }
            // He so quy doi: ghi tren lo luc nhap; lo khong ghi thi lay danh muc. Don vi nhap lay cung nguon.
            sb.Append("CAST(CASE WHEN M.TDL_IMP_UNIT_ID IS NOT NULL THEN M.TDL_IMP_UNIT_CONVERT_RATIO ELSE T.IMP_UNIT_CONVERT_RATIO END AS NUMBER(30,6)) AS CONVERT_RATIO, ");
            sb.Append("IU.SERVICE_UNIT_NAME AS IMP_UNIT_NAME, ");
            sb.Append("M.TDL_BID_NUMBER AS BID_NUMBER, MC.MEDICAL_CONTRACT_CODE AS CONTRACT_CODE, ");
            sb.Append("M.PACKAGE_NUMBER AS PACKAGE_NUMBER, CAST(M.EXPIRED_DATE AS NUMBER(18,0)) AS EXPIRED_DATE, ");
            sb.Append(isMedicine ? "CAST(NULL AS VARCHAR2(100)) AS SERIAL_NUMBER, " : "L.SERIAL_NUMBER AS SERIAL_NUMBER, ");
            sb.Append("T.RECORDING_TRANSACTION AS RECORDING_TRANSACTION, MA.MANUFACTURER_NAME AS MANUFACTURER_NAME, ");
            sb.Append("M.NATIONAL_NAME AS NATIONAL_NAME, M.").Append(regCol).Append(" AS REGISTER_NUMBER, M.CONCENTRA AS CONCENTRA, ");
            sb.Append("SRC.IMP_SOURCE_CODE AS IMP_SOURCE_CODE, ");
            sb.Append("CAST(L.MODIFY_TIME AS NUMBER(18,0)) AS LINE_MODIFY_TIME, CAST(M.MODIFY_TIME AS NUMBER(18,0)) AS LOT_MODIFY_TIME ");
            sb.Append("FROM ").Append(lineTable).Append(" L ");
            sb.Append("JOIN ").Append(lotTable).Append(" M ON M.ID = L.").Append(lotIdCol).Append(" ");
            sb.Append("JOIN ").Append(typeTable).Append(" T ON T.ID = M.").Append(typeIdCol).Append(" ");
            sb.Append("LEFT JOIN HIS_SERVICE_UNIT U ON U.ID = T.TDL_SERVICE_UNIT_ID ");
            sb.Append("LEFT JOIN HIS_SERVICE_UNIT IU ON IU.ID = NVL(M.TDL_IMP_UNIT_ID, T.IMP_UNIT_ID) ");
            sb.Append("LEFT JOIN HIS_MEDICAL_CONTRACT MC ON MC.ID = M.MEDICAL_CONTRACT_ID ");
            sb.Append("LEFT JOIN HIS_MANUFACTURER MA ON MA.ID = M.MANUFACTURER_ID ");
            sb.Append("LEFT JOIN HIS_IMP_SOURCE SRC ON SRC.ID = M.IMP_SOURCE_ID ");
            sb.Append("WHERE NVL(L.IS_DELETE,0) = 0 AND ").Append(CmsUtil.InLong("L." + parentCol, parentIds));
            sb.Append(" ORDER BY L.").Append(parentCol).Append(", L.ID");

            return DAOWorker.SqlDAO.GetSql<CmsReceiptLineRaw>(sb.ToString()) ?? new List<CmsReceiptLineRaw>();
        }
    }
}
