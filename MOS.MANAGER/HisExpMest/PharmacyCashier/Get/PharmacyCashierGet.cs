using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.PharmacyCashier.Get
{
    class PharmacyCashierGet : BusinessBase
    {
        internal PharmacyCashierGet()
            : base()
        {
        }

        internal PharmacyCashierGet(CommonParam param)
            : base(param)
        {
        }

        internal List<DHisTransExpSDO> Get(DHisTransExpFilter filter)
        {
            try
            {
                //thu tu AddP/AddIn phai trung thu tu placeholder trong text SQL (DAO bind theo vi tri)
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                StringBuilder sb = new StringBuilder();
                sb.Append("SELECT * FROM D_HIS_TRANS_EXP WHERE (MEDI_STOCK_ID = :").Append(SqlBind.AddP(sqlParams, filter.MEDI_STOCK_ID))
                    .Append(" OR CASHIER_ROOM_ID = :").Append(SqlBind.AddP(sqlParams, filter.CASHIER_ROOM_ID)).Append(") ");

                if (IsNotNullOrEmpty(filter.TYPE_IDs))
                {
                    sb.Append(" AND ").Append(SqlBind.AddIn(sqlParams, "TYPE_ID", filter.TYPE_IDs));
                }
                if (!string.IsNullOrWhiteSpace(filter.ACCOUNT_BOOK_CODE__EXACT))
                {
                    sb.Append(" AND ACCOUNT_BOOK_CODE IS NOT NULL AND ACCOUNT_BOOK_CODE = :").Append(SqlBind.AddP(sqlParams, filter.ACCOUNT_BOOK_CODE__EXACT));
                }
                if (!string.IsNullOrWhiteSpace(filter.KEY_WORD))
                {
                    //moi placeholder mot khoa rieng, mau LIKE bind ca chuoi %...%
                    string keyword = "%" + filter.KEY_WORD.Trim().ToLower() + "%";
                    sb.Append(" AND (LOWER(TDL_PATIENT_CODE) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" OR LOWER(TDL_PATIENT_NAME) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" OR LOWER(TRANSACTION_CODE) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" OR LOWER(TREATMENT_CODE) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" OR LOWER(EXP_MEST_CODE) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" OR LOWER(SYMBOL_CODE) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" OR LOWER(TEMPLATE_CODE) LIKE :").Append(SqlBind.AddP(sqlParams, keyword))
                        .Append(" )");
                }
                if (filter.NUM_ORDER__EQUAL.HasValue)
                {
                    sb.Append(" AND NUM_ORDER IS NOT NULL AND NUM_ORDER = :").Append(SqlBind.AddP(sqlParams, filter.NUM_ORDER__EQUAL.Value));
                }
                if (!string.IsNullOrWhiteSpace(filter.EXP_MEST_CODE__EXACT))
                {
                    //do trong truong hop 1 giao dich gan voi nhieu phieu xuat thi truong EXP_MEST_CODE hien thi duoi dang cac ma phieu xuat ngan cach bang dau phay
                    sb.Append(" AND EXP_MEST_CODE IS NOT NULL AND  ',' || EXP_MEST_CODE || ',' LIKE :").Append(SqlBind.AddP(sqlParams, "%," + filter.EXP_MEST_CODE__EXACT + ",%"));
                }
                if (!string.IsNullOrWhiteSpace(filter.ACCOUNT_BOOK_NAME))
                {
                    sb.Append(" AND ACCOUNT_BOOK_NAME IS NOT NULL AND ACCOUNT_BOOK_NAME LIKE :").Append(SqlBind.AddP(sqlParams, "%" + filter.ACCOUNT_BOOK_NAME + "%"));
                }
                if (filter.CREATE_TIME_FROM.HasValue)
                {
                    sb.Append(" AND CREATE_TIME >= :").Append(SqlBind.AddP(sqlParams, filter.CREATE_TIME_FROM.Value));
                }
                if (filter.CREATE_TIME_TO.HasValue)
                {
                    sb.Append(" AND CREATE_TIME <= :").Append(SqlBind.AddP(sqlParams, filter.CREATE_TIME_TO.Value));
                }
                if (!string.IsNullOrWhiteSpace(filter.SYMBOL_CODE))
                {
                    sb.Append(" AND SYMBOL_CODE LIKE :").Append(SqlBind.AddP(sqlParams, "%" + filter.SYMBOL_CODE + "%"));
                }
                if (!string.IsNullOrWhiteSpace(filter.TEMPLATE_CODE))
                {
                    sb.Append(" AND TEMPLATE_CODE LIKE :").Append(SqlBind.AddP(sqlParams, "%" + filter.TEMPLATE_CODE + "%"));
                }
                if (!string.IsNullOrWhiteSpace(filter.TREATMENT_CODE__EXACT))
                {
                    sb.Append(" AND TREATMENT_CODE IS NOT NULL AND TREATMENT_CODE = :").Append(SqlBind.AddP(sqlParams, filter.TREATMENT_CODE__EXACT));
                }
                if (filter.TYPE_ID.HasValue)
                {
                    sb.Append(" AND TYPE_ID = :").Append(SqlBind.AddP(sqlParams, filter.TYPE_ID.Value));
                }
                List<DHisTransExpSDO> data = DAOWorker.SqlDAO.GetSql<DHisTransExpSDO>(sb.ToString(), sqlParams);
                //sort va paging lai du lieu
                int start = param.Start.HasValue ? param.Start.Value : 0;
                int limit = param.Limit.HasValue ? param.Limit.Value : Int32.MaxValue;
                param.Count = data.Count;

                return data.AsQueryable().OrderByProperty(filter.ORDER_FIELD, filter.ORDER_DIRECTION).Skip(start).Take(limit).ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
