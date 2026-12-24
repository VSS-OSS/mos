using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMedicineType;
using MOS.MANAGER.HisSupplyOrderDetail;
using MOS.SDO;
using MOS.UTILITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Ham dung chung cua don dat hang (quy trinh cung ung)
    /// </summary>
    static class HisSupplyOrderUtil
    {
        internal const short STT__NHAP = 1;
        internal const short STT__DA_DAT = 2;
        internal const short STT__DA_HUY = 3;

        internal const short MAIL_STT__CHUA_GUI = 1;
        internal const short MAIL_STT__DANG_GUI = 2;
        internal const short MAIL_STT__THANH_CONG = 3;
        internal const short MAIL_STT__LOI = 4;

        //Do dai theo cot HIS_SUPPLY_ORDER
        internal const int MAX_BYTE__CANCEL_REASON = 1000;
        internal const int MAX_BYTE__MAIL_TO = 500;
        internal const int MAX_BYTE__MAIL_ERROR = 2000;
        internal const int MAX_BYTE__MAIL_CC = 500;
        internal const int MAX_BYTE__MAIL_FROM = 200;
        internal const int MAX_BYTE__MAIL_SUBJECT = 1000;

        //Do dai theo cot HIS_SUPPLY_ORDER_DETAIL.NOTE va HIS_SUPPLY_ORDER.DESCRIPTION
        internal const int MAX_BYTE__NOTE = 1000;
        internal const int MAX_BYTE__DESCRIPTION = 1000;

        internal const string SQL__RAISE_IF_NO_ROW_UPDATED = "IF SQL%ROWCOUNT = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'HIS_SUPPLY_ORDER_DATA_CHANGED'); END IF";

        internal static string Key(bool isMaterial, long typeId)
        {
            return (isMaterial ? "A" : "E") + typeId;
        }

        internal static V_HIS_SUPPLY_ORDER GetViewById(long id)
        {
            HisSupplyOrderViewFilterQuery filter = new HisSupplyOrderViewFilterQuery();
            filter.ID = id;
            List<V_HIS_SUPPLY_ORDER> list = new HisSupplyOrderGet().GetView(filter);
            return list != null ? list.FirstOrDefault() : null;
        }

        internal static List<HisSupplyOrderResultSDO> GetResults(List<long> orderIds)
        {
            List<HisSupplyOrderResultSDO> result = new List<HisSupplyOrderResultSDO>();
            if (orderIds == null || orderIds.Count == 0)
            {
                return result;
            }
            HisSupplyOrderViewFilterQuery filter = new HisSupplyOrderViewFilterQuery();
            filter.IDs = orderIds;
            List<V_HIS_SUPPLY_ORDER> orders = new HisSupplyOrderGet().GetView(filter) ?? new List<V_HIS_SUPPLY_ORDER>();
            List<HisSupplyOrderDetailSDO> details = HisSupplyOrderDetailUtil.GetDetailSDOs(orderIds);
            foreach (long id in orderIds)
            {
                V_HIS_SUPPLY_ORDER order = orders.FirstOrDefault(o => o.ID == id);
                if (order != null)
                {
                    HisSupplyOrderResultSDO r = new HisSupplyOrderResultSDO();
                    r.SupplyOrder = order;
                    r.Details = details.Where(o => o.SUPPLY_ORDER_ID == id).ToList();
                    result.Add(r);
                }
            }
            return result;
        }

        /// <summary>
        /// Danh muc loai thuoc / vat tu theo id, doc thang DB (gia, thue co the vua duoc ke toan sua)
        /// </summary>
        internal static void LoadTypes(List<long> medicineTypeIds, List<long> materialTypeIds, ref Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, ref Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            List<long> metyIds = medicineTypeIds != null ? medicineTypeIds.Distinct().ToList() : new List<long>();
            List<long> matyIds = materialTypeIds != null ? materialTypeIds.Distinct().ToList() : new List<long>();
            medicineTypes = ((metyIds.Count > 0 ? new HisMedicineTypeGet().GetByIds(metyIds) : null) ?? new List<HIS_MEDICINE_TYPE>()).ToDictionary(o => o.ID);
            materialTypes = ((matyIds.Count > 0 ? new HisMaterialTypeGet().GetByIds(matyIds) : null) ?? new List<HIS_MATERIAL_TYPE>()).ToDictionary(o => o.ID);
        }

        /// <summary>
        /// He so quy doi lay tu danh muc; khong khai bao hoac khong hop le (&lt;= 0) thi coi la 1 (quy cach = don vi tinh)
        /// </summary>
        internal static decimal GetConvertRatio(decimal? ratio)
        {
            return ratio.HasValue && ratio.Value > 0 ? ratio.Value : 1;
        }

        /// <summary>
        /// So du cung ung theo mat hang + kho, cong don khong loc theo ky (C29). Truoc khi chot so du dau (Q11) chi tinh tu chung tu phat sinh trong he thong.
        /// F: SL duyet cac phieu du tru cung ung Da duyet cua kho. O: so luong dong cac don Da xac nhan dat cua kho. R = F - O.
        /// N: luong dong cac phieu nhap NCC co don doi chieu cua kho, phieu o Yeu cau hoac Da duyet.
        /// Co it nhat 1 danh sach mat hang: chi tra cac mat hang duoc truyen (ke ca mat hang chua co chung tu, so = 0); loai co danh sach rong khong tra dong nao.
        /// Ca 2 danh sach deu rong (v1.6, muc 3.2.7.1): tra moi mat hang cua kho co it nhat 1 trong F, O, N khac 0; thuoc truoc, vat tu sau, moi nhom theo ten.
        /// </summary>
        internal static Dictionary<string, HisSupplyOrderBalanceSDO> GetBalance(long mediStockId, List<long> medicineTypeIds, List<long> materialTypeIds)
        {
            List<long> metyIds = medicineTypeIds != null ? medicineTypeIds.Distinct().ToList() : new List<long>();
            List<long> matyIds = materialTypeIds != null ? materialTypeIds.Distinct().ToList() : new List<long>();
            bool isAllOfStock = metyIds.Count == 0 && matyIds.Count == 0;
            Dictionary<string, HisSupplyOrderBalanceSDO> result = new Dictionary<string, HisSupplyOrderBalanceSDO>();
            foreach (long id in metyIds)
            {
                result[Key(false, id)] = new HisSupplyOrderBalanceSDO { TypeId = id, IsMaterial = false };
            }
            foreach (long id in matyIds)
            {
                result[Key(true, id)] = new HisSupplyOrderBalanceSDO { TypeId = id, IsMaterial = true };
            }

            //Chi loc theo kho roi doi chieu mat hang trong bo nho: chung tu cung ung cua 1 kho it,
            //cau SQL co dinh (khong dai ra theo danh sach mat hang, khong vuong gioi han 1000 phan tu cua IN trong Oracle)
            string impStt = IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__REQUEST + ", " + IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__APPROVAL;

            //YM dung lam ma loai so: 1 = F, 2 = O, 3 = N
            string sql = "SELECT ANME.MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, 1 AS YM, NVL(SUM(NVL(ANME.APPROVAL_AMOUNT, 0)), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_ANTICIPATE_METY ANME JOIN HIS_ANTICIPATE ANTI ON ANTI.ID = ANME.ANTICIPATE_ID"
                + " WHERE ANTI.SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET + " AND NVL(ANTI.IS_DELETE, 0) = 0 AND ANTI.RECEIVE_MEDI_STOCK_ID = :param1"
                + " GROUP BY ANME.MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT ANMA.MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, 1 AS YM, NVL(SUM(NVL(ANMA.APPROVAL_AMOUNT, 0)), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_ANTICIPATE_MATY ANMA JOIN HIS_ANTICIPATE ANTI ON ANTI.ID = ANMA.ANTICIPATE_ID"
                + " WHERE ANTI.SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET + " AND NVL(ANTI.IS_DELETE, 0) = 0 AND ANTI.RECEIVE_MEDI_STOCK_ID = :param2"
                + " GROUP BY ANMA.MATERIAL_TYPE_ID"
                + " UNION ALL"
                + " SELECT SODE.MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, 2 AS YM, NVL(SUM(SODE.AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_SUPPLY_ORDER_DETAIL SODE JOIN HIS_SUPPLY_ORDER SPOR ON SPOR.ID = SODE.SUPPLY_ORDER_ID"
                + " WHERE SPOR.SUPPLY_ORDER_STT = " + STT__DA_DAT + " AND SPOR.MEDI_STOCK_ID = :param3"
                + " AND SODE.MEDICINE_TYPE_ID IS NOT NULL GROUP BY SODE.MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT SODE.MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, 2 AS YM, NVL(SUM(SODE.AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_SUPPLY_ORDER_DETAIL SODE JOIN HIS_SUPPLY_ORDER SPOR ON SPOR.ID = SODE.SUPPLY_ORDER_ID"
                + " WHERE SPOR.SUPPLY_ORDER_STT = " + STT__DA_DAT + " AND SPOR.MEDI_STOCK_ID = :param4"
                + " AND SODE.MATERIAL_TYPE_ID IS NOT NULL GROUP BY SODE.MATERIAL_TYPE_ID"
                + " UNION ALL"
                + " SELECT MEDI.MEDICINE_TYPE_ID AS TYPE_ID, 0 AS IS_MATERIAL, 3 AS YM, NVL(SUM(IMMM.AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MEDICINE IMMM ON IMMM.IMP_MEST_ID = IMME.ID JOIN HIS_MEDICINE MEDI ON MEDI.ID = IMMM.MEDICINE_ID"
                + " WHERE IMME.SUPPLY_ORDER_ID IS NOT NULL AND IMME.MEDI_STOCK_ID = :param5"
                + " AND IMME.IMP_MEST_TYPE_ID = " + IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC + " AND IMME.IMP_MEST_STT_ID IN (" + impStt + ")"
                + " AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMM.IS_DELETE, 0) = 0"
                + " GROUP BY MEDI.MEDICINE_TYPE_ID"
                + " UNION ALL"
                + " SELECT MATE.MATERIAL_TYPE_ID AS TYPE_ID, 1 AS IS_MATERIAL, 3 AS YM, NVL(SUM(IMMA.AMOUNT), 0) AS AMOUNT, 0 AS AMOUNT_2"
                + " FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MATERIAL IMMA ON IMMA.IMP_MEST_ID = IMME.ID JOIN HIS_MATERIAL MATE ON MATE.ID = IMMA.MATERIAL_ID"
                + " WHERE IMME.SUPPLY_ORDER_ID IS NOT NULL AND IMME.MEDI_STOCK_ID = :param6"
                + " AND IMME.IMP_MEST_TYPE_ID = " + IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC + " AND IMME.IMP_MEST_STT_ID IN (" + impStt + ")"
                + " AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMA.IS_DELETE, 0) = 0"
                + " GROUP BY MATE.MATERIAL_TYPE_ID";

            List<HisAnticipateSupplyAmountRow> rows = DAOWorker.SqlDAO.GetSql<HisAnticipateSupplyAmountRow>(sql, mediStockId, mediStockId, mediStockId, mediStockId, mediStockId, mediStockId);
            if (rows == null)
            {
                throw new Exception("Truy van so du cung ung that bai. sql: " + sql);
            }
            foreach (HisAnticipateSupplyAmountRow r in rows)
            {
                bool isMaterial = r.IS_MATERIAL == 1;
                string key = Key(isMaterial, r.TYPE_ID);
                HisSupplyOrderBalanceSDO b = null;
                if (!result.TryGetValue(key, out b))
                {
                    if (!isAllOfStock)
                    {
                        continue;
                    }
                    b = new HisSupplyOrderBalanceSDO { TypeId = r.TYPE_ID, IsMaterial = isMaterial };
                    result[key] = b;
                }
                if (r.YM == 1) b.ApprovedAmount += r.AMOUNT;
                else if (r.YM == 2) b.OrderedAmount += r.AMOUNT;
                else if (r.YM == 3) b.NewAmount += r.AMOUNT;
            }
            foreach (HisSupplyOrderBalanceSDO b in result.Values)
            {
                b.RemainAmount = b.ApprovedAmount - b.OrderedAmount;
            }
            if (isAllOfStock)
            {
                result = SortAllOfStock(result.Values.Where(o => o.ApprovedAmount != 0 || o.OrderedAmount != 0 || o.NewAmount != 0).ToList());
            }
            return result;
        }

        /// <summary>
        /// Thuoc truoc, vat tu sau, moi nhom theo ten mat hang (ten lay tu danh muc, chia lo de khong vuot 1000 phan tu IN)
        /// </summary>
        private static Dictionary<string, HisSupplyOrderBalanceSDO> SortAllOfStock(List<HisSupplyOrderBalanceSDO> list)
        {
            Dictionary<long, string> metyNames = new Dictionary<long, string>();
            Dictionary<long, string> matyNames = new Dictionary<long, string>();
            List<long> metyIds = list.Where(o => !o.IsMaterial).Select(o => o.TypeId).ToList();
            List<long> matyIds = list.Where(o => o.IsMaterial).Select(o => o.TypeId).ToList();
            const int BATCH = 500;
            for (int i = 0; i < metyIds.Count; i += BATCH)
            {
                List<HIS_MEDICINE_TYPE> types = new HisMedicineTypeGet().GetByIds(metyIds.Skip(i).Take(BATCH).ToList());
                if (types != null) types.ForEach(o => metyNames[o.ID] = o.MEDICINE_TYPE_NAME);
            }
            for (int i = 0; i < matyIds.Count; i += BATCH)
            {
                List<HIS_MATERIAL_TYPE> types = new HisMaterialTypeGet().GetByIds(matyIds.Skip(i).Take(BATCH).ToList());
                if (types != null) types.ForEach(o => matyNames[o.ID] = o.MATERIAL_TYPE_NAME);
            }
            Func<HisSupplyOrderBalanceSDO, string> name = o =>
            {
                string s = null;
                if (o.IsMaterial) matyNames.TryGetValue(o.TypeId, out s);
                else metyNames.TryGetValue(o.TypeId, out s);
                return s ?? "";
            };
            Dictionary<string, HisSupplyOrderBalanceSDO> sorted = new Dictionary<string, HisSupplyOrderBalanceSDO>();
            foreach (HisSupplyOrderBalanceSDO b in list.OrderBy(o => o.IsMaterial).ThenBy(name, StringComparer.CurrentCultureIgnoreCase).ThenBy(o => o.TypeId))
            {
                sorted[Key(b.IsMaterial, b.TypeId)] = b;
            }
            return sorted;
        }


        /// <summary>
        /// Phut coi la "dang gui": qua moc nay thi lan gui truoc da dung giua chung, cho gui lai
        /// </summary>
        private const int SENDING_TIMEOUT_MINUTE = 10;

        /// <summary>
        /// Dieu kien SQL "don khong dang gui mail". Phai NVL vi don chua gui de trong 2 cot,
        /// thieu thi dieu kien ra NULL, moi lan sua don nhap deu bao loi.
        /// </summary>
        internal static string SqlNotSending(Dictionary<string, object> ps)
        {
            //Khong tru thang 1000 tren so yyyyMMddHHmmss vi sai khi qua dau gio
            long moc = long.Parse(DateTime.Now.AddMinutes(-SENDING_TIMEOUT_MINUTE).ToString("yyyyMMddHHmmss"));
            return " AND NOT (NVL(MAIL_STT, 0) = " + MAIL_STT__DANG_GUI + " AND NVL(LAST_MAIL_TIME, 0) >= :" + SqlBind.AddP(ps, moc) + ")";
        }

        /// <summary>
        /// Don dang co lan gui mail chua ket thuc (kiem tren du lieu vua doc, de bao loi ro thay vi ma loi chung)
        /// </summary>
        internal static bool IsSending(HIS_SUPPLY_ORDER order)
        {
            if (order == null || (order.MAIL_STT ?? 0) != MAIL_STT__DANG_GUI)
            {
                return false;
            }
            long moc = long.Parse(DateTime.Now.AddMinutes(-SENDING_TIMEOUT_MINUTE).ToString("yyyyMMddHHmmss"));
            return (order.LAST_MAIL_TIME ?? 0) >= moc;
        }

        internal static bool CheckNotSending(CommonParam param, HIS_SUPPLY_ORDER order)
        {
            if (IsSending(order))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDangGuiMail, order.SUPPLY_ORDER_CODE);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ghep cau chan "khong cap nhat duoc dong nao" vao cung mot chuoi voi cau UPDATE/DELETE.
        /// SqlExecute chay moi phan tu cua sqls thanh mot lenh rieng, de rieng thi SQL%ROWCOUNT la NULL va khong bao gio bao loi.
        /// </summary>
        internal static string WithRaise(string sql)
        {
            return sql + "; " + SQL__RAISE_IF_NO_ROW_UPDATED;
        }

        internal static string GetMediStockCode(long mediStockId)
        {
            V_HIS_MEDI_STOCK stock = HisMediStockCFG.DATA != null ? HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == mediStockId) : null;
            return stock != null ? stock.MEDI_STOCK_CODE : null;
        }

        /// <summary>
        /// Co dong; SL dat > 0; mat hang ton tai va dang hoat dong; moi mat hang chi 1 dong (1 NCC).
        /// skipActiveTypeIds: mat hang da co san trong don thi khong kiem IS_ACTIVE nua (khoa mat hang giua chung van sua duoc don).
        /// </summary>
        internal static bool CheckLines(CommonParam param, List<HisSupplyOrderLineSDO> lines,
            ref Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, ref Dictionary<long, HIS_MATERIAL_TYPE> materialTypes, List<string> skipActiveKeys = null)
        {
            if (lines == null || lines.Count == 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaCoMatHang);
                return false;
            }
            if (lines.Exists(o => o == null))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                return false;
            }
            LoadTypes(lines.Where(o => !o.IsMaterial).Select(o => o.TypeId).ToList(),
                lines.Where(o => o.IsMaterial).Select(o => o.TypeId).ToList(), ref medicineTypes, ref materialTypes);
            foreach (HisSupplyOrderLineSDO line in lines)
            {
                string typeName = GetTypeName(line.IsMaterial, line.TypeId, medicineTypes, materialTypes);
                bool exists;
                bool active;
                if (line.IsMaterial)
                {
                    HIS_MATERIAL_TYPE t = null;
                    exists = materialTypes.TryGetValue(line.TypeId, out t);
                    active = exists && t.IS_ACTIVE == Constant.IS_TRUE;
                }
                else
                {
                    HIS_MEDICINE_TYPE t = null;
                    exists = medicineTypes.TryGetValue(line.TypeId, out t);
                    active = exists && t.IS_ACTIVE == Constant.IS_TRUE;
                }
                bool skipActive = skipActiveKeys != null && skipActiveKeys.Contains(Key(line.IsMaterial, line.TypeId));
                if (!exists || (!active && !skipActive))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangKhongHopLe, typeName);
                    return false;
                }
                if (line.Amount <= 0m)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_SoLuongDatPhaiLonHon0, typeName);
                    return false;
                }
                if (HisAnticipateSupplyUtil.IsTooLong(line.Note, MAX_BYTE__NOTE))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_GhiChuQuaDai, typeName, MAX_BYTE__NOTE.ToString());
                    return false;
                }
            }
            HisSupplyOrderLineSDO dup = lines.GroupBy(o => Key(o.IsMaterial, o.TypeId)).Where(g => g.Count() > 1).Select(g => g.First()).FirstOrDefault();
            if (dup != null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_MatHangChonNhieuNhaCungCap, GetTypeName(dup.IsMaterial, dup.TypeId, medicineTypes, materialTypes));
                return false;
            }
            return true;
        }

        internal static string GetTypeName(bool isMaterial, long typeId, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            if (isMaterial)
            {
                HIS_MATERIAL_TYPE t = null;
                return materialTypes != null && materialTypes.TryGetValue(typeId, out t) ? t.MATERIAL_TYPE_CODE + " - " + t.MATERIAL_TYPE_NAME : typeId.ToString();
            }
            HIS_MEDICINE_TYPE m = null;
            return medicineTypes != null && medicineTypes.TryGetValue(typeId, out m) ? m.MEDICINE_TYPE_CODE + " - " + m.MEDICINE_TYPE_NAME : typeId.ToString();
        }

        /// <summary>
        /// Cap ma don moi qua PKG_SUPPLY_ORDER_CODE.PRO_GET. Tra null neu loi (goi khong duoc, hoac thu tuc tra null).
        /// </summary>
        internal static string GetNextCode(string prefix, long time)
        {
            string result = null;
            string storedSql = "PKG_SUPPLY_ORDER_CODE.PRO_GET";
            try
            {
                //Tham so duoc gan theo vi tri, thu tu phai dung thu tu khai bao cua thu tuc
                OracleParameter prefixPar = new OracleParameter("P_PREFIX", OracleDbType.Varchar2)
                {
                    Direction = ParameterDirection.Input,
                    Value = prefix
                };
                OracleParameter timePar = new OracleParameter("P_TIME", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = time
                };
                //Thieu do dai 50 thi loi ORA-06502
                OracleParameter codePar = new OracleParameter("P_SUPPLY_ORDER_CODE", OracleDbType.Varchar2, 50)
                {
                    Direction = ParameterDirection.Output
                };

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(CodeOutputHandler, ref resultHolder, storedSql, prefixPar, timePar, codePar))
                {
                    result = (string)resultHolder;
                }
                else
                {
                    LogSystem.Error("Goi " + storedSql + " that bai. Prefix: " + prefix + ", Time: " + time);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        private static void CodeOutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                //P_SUPPLY_ORDER_CODE la tham so cuoi cung
                OracleParameter outputParam = parameters != null && parameters.Length > 0 ? parameters[parameters.Length - 1] : null;
                if (outputParam != null && outputParam.Value != null && outputParam.Value != DBNull.Value)
                {
                    string raw = outputParam.Value.ToString();
                    //Gia tri null cua Oracle doc ra chuoi "null"
                    if (!String.IsNullOrWhiteSpace(raw) && !Constant.DB_NULL_STR.Equals(raw))
                    {
                        resultHolder = raw;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal static void SetMessageWhenFail(CommonParam param, List<HIS_SUPPLY_ORDER> olds, string action)
        {
            bool changed = false;
            foreach (HIS_SUPPLY_ORDER old in olds)
            {
                HIS_SUPPLY_ORDER now = new HisSupplyOrderGet().GetById(old.ID);
                if (now == null || now.SUPPLY_ORDER_STT != old.SUPPLY_ORDER_STT || (now.MODIFY_TIME ?? 0) != (old.MODIFY_TIME ?? 0))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, old.SUPPLY_ORDER_CODE);
                    changed = true;
                    break;
                }
            }
            if (!changed)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupplyOrder_CapNhatThatBai);
            }
            LogSystem.Warn(String.Format("{0} don dat hang that bai. ID: {1}", action, String.Join(",", olds.Select(o => o.ID))));
        }
    }
}
