using ACS.EFMODEL.DataModels;
using ACS.Filter;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.AcsUser;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Danh muc kho (Tai lieu API v0.3 muc 4.1) va danh muc nguoi dung (muc 4.2).
    /// </summary>
    class CmsCatalogGet : BusinessBase
    {
        internal CmsCatalogGet(CommonParam param)
            : base(param)
        {
        }

        internal List<CmsWarehouseTDO> GetWarehouses(CmsWarehouseFilter filter)
        {
            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT CAST(MS.ID AS NUMBER(18,0)) AS ID, CAST(MS.ROOM_ID AS NUMBER(18,0)) AS ROOM_ID, ");
            sb.Append("MS.MEDI_STOCK_CODE AS MEDI_STOCK_CODE, MS.MEDI_STOCK_NAME AS MEDI_STOCK_NAME, ");
            sb.Append("CAST(NVL(MS.IS_ACTIVE,0) AS NUMBER(18,0)) AS IS_ACTIVE, ");
            sb.Append("CAST(NVL(MS.IS_CABINET,0) AS NUMBER(18,0)) AS IS_CABINET, ");
            sb.Append("CAST(NVL(MS.IS_BUSINESS,0) AS NUMBER(18,0)) AS IS_BUSINESS, ");
            sb.Append("CAST(NVL(MS.IS_DRUG_STORE,0) AS NUMBER(18,0)) AS IS_DRUG_STORE, ");
            sb.Append("CAST(NVL(MS.DO_NOT_IMP_MEDICINE,0) AS NUMBER(18,0)) AS DO_NOT_IMP_MEDICINE, ");
            sb.Append("CAST(NVL(MS.DO_NOT_IMP_MATERIAL,0) AS NUMBER(18,0)) AS DO_NOT_IMP_MATERIAL, ");
            sb.Append("CAST(NVL(MS.IS_ALLOW_IMP_SUPPLIER,0) AS NUMBER(18,0)) AS IS_ALLOW_IMP_SUPPLIER ");
            sb.Append("FROM HIS_MEDI_STOCK MS WHERE NVL(MS.IS_DELETE,0) = 0");
            if (filter != null && filter.ActiveOnly == true)
            {
                sb.Append(" AND MS.IS_ACTIVE = 1");
            }
            sb.Append(" ORDER BY MS.MEDI_STOCK_CODE");

            List<CmsWarehouseRaw> rows = DAOWorker.SqlDAO.GetSql<CmsWarehouseRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsWarehouseRaw>();
            return rows.Select(o => new CmsWarehouseTDO
            {
                WarehouseCode = o.MEDI_STOCK_CODE,
                WarehouseName = o.MEDI_STOCK_NAME,
                WarehouseType = WarehouseType(o),
                Active = CmsUtil.IsTrue(o.IS_ACTIVE),
                AllowSupplierImport = CmsUtil.IsTrue(o.IS_ALLOW_IMP_SUPPLIER)
            }).ToList();
        }

        /// <summary>HIS khong co loai kho: suy ra tu co cua kho (Tai lieu API v0.3 muc 4.1).</summary>
        private static string WarehouseType(CmsWarehouseRaw o)
        {
            if (CmsUtil.IsTrue(o.IS_CABINET)) return "TU_TRUC";
            if (CmsUtil.IsTrue(o.IS_BUSINESS) || CmsUtil.IsTrue(o.IS_DRUG_STORE)) return "NHA_THUOC";
            if (CmsUtil.IsTrue(o.DO_NOT_IMP_MATERIAL)) return "THUOC";
            if (CmsUtil.IsTrue(o.DO_NOT_IMP_MEDICINE)) return "VTYT";
            return null;
        }

        internal List<CmsUserTDO> GetUsers(CmsUserFilter filter)
        {
            string warehouseCode = filter != null ? CmsUtil.Clean(filter.WarehouseCode) : null;

            List<object> ps = new List<object>();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT E.LOGINNAME AS LOGINNAME, E.TDL_USERNAME AS USERNAME, E.TITLE AS TITLE, D.DEPARTMENT_NAME AS DEPARTMENT_NAME, ");
            sb.Append("E.TDL_EMAIL AS EMAIL, E.TDL_MOBILE AS MOBILE, CAST(NVL(E.IS_ACTIVE,0) AS NUMBER(18,0)) AS IS_ACTIVE ");
            sb.Append("FROM HIS_EMPLOYEE E LEFT JOIN HIS_DEPARTMENT D ON D.ID = E.DEPARTMENT_ID ");
            sb.Append("WHERE NVL(E.IS_DELETE,0) = 0 AND E.LOGINNAME IS NOT NULL");
            if (warehouseCode != null)
            {
                sb.Append(" AND E.LOGINNAME IN (SELECT UR.LOGINNAME FROM HIS_USER_ROOM UR JOIN HIS_MEDI_STOCK MS ON MS.ROOM_ID = UR.ROOM_ID");
                sb.Append(" WHERE NVL(UR.IS_DELETE,0) = 0 AND MS.MEDI_STOCK_CODE = ").Append(CmsUtil.P(ps, warehouseCode)).Append(")");
            }
            sb.Append(" ORDER BY E.LOGINNAME");
            List<CmsEmployeeRaw> employees = DAOWorker.SqlDAO.GetSql<CmsEmployeeRaw>(sb.ToString(), ps.ToArray()) ?? new List<CmsEmployeeRaw>();
            if (employees.Count == 0) return new List<CmsUserTDO>();

            // Kho nguoi dung duoc lam viec: quyen vao phong cua kho
            string sqlStock = "SELECT UR.LOGINNAME AS LOGINNAME, MS.MEDI_STOCK_CODE AS MEDI_STOCK_CODE FROM HIS_USER_ROOM UR "
                + "JOIN HIS_MEDI_STOCK MS ON MS.ROOM_ID = UR.ROOM_ID WHERE NVL(UR.IS_DELETE,0) = 0 AND NVL(MS.IS_DELETE,0) = 0";
            List<CmsUserStockRaw> stocks = DAOWorker.SqlDAO.GetSql<CmsUserStockRaw>(sqlStock) ?? new List<CmsUserStockRaw>();
            Dictionary<string, List<string>> stockByUser = stocks.Where(o => o.LOGINNAME != null)
                .GroupBy(o => o.LOGINNAME.ToLower())
                .ToDictionary(g => g.Key, g => g.Select(o => o.MEDI_STOCK_CODE).Where(o => o != null).Distinct().OrderBy(o => o).ToList());

            // Trang thai tai khoan dang nhap (ACS). Loi goi ACS: chi dung trang thai nhan vien.
            Dictionary<string, bool> acsActive = this.GetAcsActive();

            List<CmsUserTDO> result = new List<CmsUserTDO>();
            foreach (CmsEmployeeRaw e in employees)
            {
                string key = e.LOGINNAME.ToLower();
                bool active = CmsUtil.IsTrue(e.IS_ACTIVE);
                bool acs;
                if (active && acsActive != null && acsActive.TryGetValue(key, out acs))
                {
                    active = acs;
                }
                if (filter != null && filter.ActiveOnly == true && !active) continue;

                List<string> codes;
                result.Add(new CmsUserTDO
                {
                    UserCode = e.LOGINNAME,
                    FullName = CmsUtil.Clean(e.USERNAME),
                    Position = CmsUtil.Clean(e.TITLE),
                    Department = CmsUtil.Clean(e.DEPARTMENT_NAME),
                    Email = CmsUtil.Clean(e.EMAIL),
                    Phone = CmsUtil.Clean(e.MOBILE),
                    Active = active,
                    WarehouseCodes = stockByUser.TryGetValue(key, out codes) ? codes : new List<string>()
                });
            }
            return result;
        }

        private Dictionary<string, bool> GetAcsActive()
        {
            try
            {
                List<ACS_USER> users = new AcsUserGet(new CommonParam()).GetByWrapper(new AcsUserFilter());
                if (users == null) return null;
                Dictionary<string, bool> dic = new Dictionary<string, bool>();
                foreach (ACS_USER u in users)
                {
                    if (String.IsNullOrWhiteSpace(u.LOGINNAME)) continue;
                    dic[u.LOGINNAME.ToLower()] = u.IS_ACTIVE == 1;
                }
                return dic;
            }
            catch (Exception ex)
            {
                LogSystem.Warn("CongMuaSam: khong lay duoc trang thai tai khoan ACS, dung trang thai nhan vien. " + ex.Message);
                return null;
            }
        }
    }
}
