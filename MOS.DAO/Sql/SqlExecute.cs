using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using MOS.EFMODEL.Decorator;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.Objects;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MOS.DAO.Sql
{
    public delegate void ParamHandler(ref object resultHolder, params OracleParameter[] parameters);

    partial class SqlExecute : EntityBase
    {
        protected const int MAX_IN_CLAUSE_SIZE = 1000;
        protected const string IN_ANCHOR = "%IN_CLAUSE%";

        /// <summary>
        /// Execute(List, Dictionary) truoc day gop moi cau vao 1 khoi BEGIN...END, bind THEO VI TRI. Do tren DB dev 09/11/2026 (viec 62262),
        /// khuon cap nhat bean sau r148541 (51 bind/cau, SqlHelper.BuildInClause dem IN-list len >= 50):
        /// - Khoi 300 cau (15.300 bind) BIND LECH: 163/300 cau nhan nham gia tri (vd EXP_MEST_MATERIAL_ID nhan ID bean
        ///   -> ORA-02291 HIS_MATERIAL_BEAN_FK6/HIS_MEDICINE_BEAN_FK6); khoi 100 cau (5.100 bind) van dung.
        /// - Tran cung 32.768 bind / program unit -> PLS-00183 (phieu BCS 1469 dong = ~75.000 bind).
        /// - Bien dich cham theo binh phuong so bind: 2.550 bind 1,2 s; 7.650 bind 11,3 s; 15.300 bind 43,8 s.
        /// Vi vay co tham so thi luon chay tung cau trong 1 transaction, bind theo ten (ExecuteEachInTransaction).
        /// </summary>
        private const string BIND_RENAME_PREFIX = "bv";
        private const int LOG_EXECUTE_EACH_THRESHOLD = 2000;

        public bool ExecuteStored(ParamHandler paramHanler, ref object resultHolder, string storedProcedureSql, params OracleParameter[] parameters)
        {
            bool result = false;
            try
            {
                if (!String.IsNullOrEmpty(storedProcedureSql))
                {
                    using (var ctx = new AppContext())
                    {
                        OracleCommand cmd = (OracleCommand)ctx.Database.Connection.CreateCommand();
                        cmd.CommandText = storedProcedureSql;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddRange(parameters);

                        ctx.Database.Connection.Open();
                        cmd.ExecuteNonQuery();

                        paramHanler(ref resultHolder, parameters);

                        cmd.Dispose();
                        ctx.Database.Connection.Close();
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("storedProcedureSql: " + storedProcedureSql + LogUtil.TraceData("parameters:", parameters));
                result = false;
            }
            return result;
        }

        public bool Execute(string sql, params object[] parameters)
        {
            bool result = false;
            try
            {
                if (!String.IsNullOrEmpty(sql))
                {
                    using (var ctx = new AppContext())
                    {
                        ctx.Database.ExecuteSqlCommand(sql, parameters);
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Thuc thi cau lenh va tra ve so dong bi anh huong. Tra ve -1 neu co loi
        /// </summary>
        public int ExecuteWithCount(string sql, params object[] parameters)
        {
            int result = -1;
            try
            {
                if (!String.IsNullOrEmpty(sql))
                {
                    using (var ctx = new AppContext())
                    {
                        result = ctx.Database.ExecuteSqlCommand(sql, parameters);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                result = -1;
            }
            return result;
        }

        public bool Execute(List<string> sqls)
        {
            bool result = false;
            string sql = "";
            try
            {
                if (sqls != null && sqls.Count > 0)
                {
                    StringBuilder sqlBuilder = new StringBuilder();
                    foreach (string s in sqls)
                    {
                        if (!string.IsNullOrWhiteSpace(s))
                        {
                            sqlBuilder.Append(string.Format("{0};", s));
                        }
                    }

                    string tmp = sqlBuilder.ToString();

                    if (!string.IsNullOrWhiteSpace(tmp))
                    {
                        sql = string.Format("BEGIN {0} END;", tmp);
                        using (var ctx = new AppContext())
                        {
                            ctx.Database.ExecuteSqlCommand(sql);
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql);
                result = false;
            }
            return result;
        }

        public bool Execute(List<string> sqls, params object[] parameters)
        {
            bool result = false;
            string sql = "";
            try
            {
                if (sqls != null && sqls.Count > 0)
                {
                    StringBuilder sqlBuilder = new StringBuilder();
                    foreach (string s in sqls)
                    {
                        if (!string.IsNullOrWhiteSpace(s))
                        {
                            sqlBuilder.Append(string.Format("{0};", s));
                        }
                    }

                    string tmp = sqlBuilder.ToString();

                    if (!string.IsNullOrWhiteSpace(tmp))
                    {
                        sql = string.Format("BEGIN {0} END;", tmp);
                        using (var ctx = new AppContext())
                        {
                            ctx.Database.ExecuteSqlCommand(sql, parameters);
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql);
                result = false;
            }
            return result;
        }

        public bool Execute(List<string> sqls, Dictionary<string, object> parameters)
        {
            if (sqls != null && sqls.Count > 0 && parameters != null && parameters.Count > 0)
            {
                return this.ExecuteEachInTransaction(sqls, parameters);
            }

            bool result = false;
            string sql = "";
            try
            {
                if (sqls != null && sqls.Count > 0)
                {
                    StringBuilder sqlBuilder = new StringBuilder();
                    foreach (string s in sqls)
                    {
                        if (!string.IsNullOrWhiteSpace(s))
                        {
                            sqlBuilder.Append(string.Format("{0};", s));
                        }
                    }

                    string tmp = sqlBuilder.ToString();

                    if (!string.IsNullOrWhiteSpace(tmp))
                    {
                        sql = string.Format("BEGIN {0} END;", tmp);
                        using (var ctx = new AppContext())
                        {
                            List<DbParameter> dbParams = new List<DbParameter>();

                            if (parameters != null)
                            {
                                foreach (var p in parameters)
                                {
                                    var dbParam = ctx.Database.Connection.CreateCommand().CreateParameter();
                                    dbParam.ParameterName = ":" + p.Key; // Oracle cần :
                                    dbParam.Value = p.Value ?? DBNull.Value;
                                    dbParams.Add(dbParam);
                                }
                            }

                            ctx.Database.ExecuteSqlCommand(sql, dbParams.ToArray());
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Nhanh cua Execute(List, Dictionary) khi co tham so:
        /// chay LAN LUOT tung cau (khong gop BEGIN...END) tren 1 connection, 1 transaction.
        /// - Loi o cau bat ky -> rollback toan bo, giu tinh "tat ca hoac khong" nhu khi chay 1 khoi, nghiep vu goi (rollback bu) khong doi.
        /// - Moi cau chi nhan tham so cua no, bind THEO TEN (BindByName) nen khong phu thuoc thu tu them vao Dictionary.
        /// </summary>
        private bool ExecuteEachInTransaction(List<string> sqls, Dictionary<string, object> parameters)
        {
            bool result = false;
            string sql = "";
            Dictionary<string, object> stmtParams = null;
            int index = 0;
            try
            {
                if (parameters.Count > LOG_EXECUTE_EACH_THRESHOLD)
                {
                    LogSystem.Info("SqlExecute.Execute: " + parameters.Count + " tham so, chay tung cau (" + sqls.Count + " cau) trong 1 transaction.");
                }
                using (var ctx = new AppContext())
                {
                    DbConnection conn = ctx.Database.Connection;
                    conn.Open();
                    try
                    {
                        using (DbTransaction tx = conn.BeginTransaction())
                        {
                            try
                            {
                                ExecuteEach(conn, tx, sqls, parameters, ref index, ref sql, ref stmtParams);
                                tx.Commit();
                                result = true;
                            }
                            catch
                            {
                                try
                                {
                                    tx.Rollback();
                                }
                                catch (Exception exRollback)
                                {
                                    LogSystem.Error(exRollback);
                                }
                                throw;
                            }
                        }
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql (cau " + (index + 1) + "/" + sqls.Count + "): " + sql + LogUtil.TraceData("parameters:", stmtParams));
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Chay lan luot tung cau trong transaction tx (khong commit/rollback o day).
        /// Placeholder co trong parameters duoc doi ten ve :bv0, :bv1... theo thu tu xuat hien trong cau, nen cac cau cung khuon
        /// (vd cap nhat bean cua tung dong phieu) co cung van ban -> Oracle dung lai cursor, khong hard parse tung cau.
        /// Cau DML (UPDATE/DELETE/INSERT/MERGE) chay nhu SQL thuong; cau khac (goi thu tuc...) boc "BEGIN ...; END;" nhu khi o trong khoi.
        /// </summary>
        private static void ExecuteEach(DbConnection conn, DbTransaction tx, List<string> sqls, Dictionary<string, object> parameters, ref int index, ref string sql, ref Dictionary<string, object> stmtParams)
        {
            // Oracle khong phan biet hoa thuong ten placeholder
            Dictionary<string, string> keyLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string key in parameters.Keys)
            {
                if (!keyLookup.ContainsKey(key))
                {
                    keyLookup[key] = key;
                }
            }

            for (index = 0; index < sqls.Count; index++)
            {
                string s = sqls[index];
                if (string.IsNullOrWhiteSpace(s))
                {
                    continue;
                }

                List<string> keys = new List<string>();
                bool hasInnerSemicolon;
                string text = NormalizeBindNames(s.Trim().TrimEnd(';').TrimEnd(), keyLookup, keys, out hasInnerSemicolon);
                // 1 chuoi chua nhieu lenh (co ';' ben trong) thi phai boc khoi nhu cu, khong chay nhu 1 cau SQL
                sql = (!hasInnerSemicolon && IsPlainDml(text)) ? text : "BEGIN " + text + "; END;";

                stmtParams = new Dictionary<string, object>();
                using (OracleCommand cmd = (OracleCommand)conn.CreateCommand())
                {
                    cmd.Transaction = (OracleTransaction)tx;
                    cmd.BindByName = true;
                    cmd.CommandText = sql;
                    for (int i = 0; i < keys.Count; i++)
                    {
                        object value = parameters[keys[i]];
                        stmtParams[keys[i]] = value;

                        OracleParameter p = cmd.CreateParameter();
                        p.ParameterName = BIND_RENAME_PREFIX + i; // BindByName: ten khong co dau ':'
                        p.Value = value ?? DBNull.Value;
                        cmd.Parameters.Add(p);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Doi ten placeholder ":ten" (chi ten co trong keyLookup) thanh ":bv{i}", i theo thu tu xuat hien lan dau; ten lap lai dung chung 1 so.
        /// keysOut[i] = khoa goc trong Dictionary ung voi :bv{i}. Placeholder khong co trong Dictionary giu nguyen (Oracle bao thieu bind nhu cu).
        /// Bo qua chuoi '...' (ke ca '' ben trong, vd 'HH24:MI:SS'), dinh danh "...", chu thich -- va /* */ (ke ca hint) va toan tu ":=".
        /// </summary>
        private static string NormalizeBindNames(string sql, Dictionary<string, string> keyLookup, List<string> keysOut, out bool hasSemicolon)
        {
            hasSemicolon = false;
            StringBuilder sb = new StringBuilder(sql.Length);
            Dictionary<string, int> indexOf = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int n = sql.Length;
            int i = 0;
            while (i < n)
            {
                char c = sql[i];
                int end = -1;
                if (c == '\'')
                {
                    end = i + 1;
                    while (end < n)
                    {
                        if (sql[end] == '\'')
                        {
                            if (end + 1 < n && sql[end + 1] == '\'')
                            {
                                end += 2;
                                continue;
                            }
                            end++;
                            break;
                        }
                        end++;
                    }
                }
                else if (c == '"')
                {
                    end = sql.IndexOf('"', i + 1);
                    end = end < 0 ? n : end + 1;
                }
                else if (c == '-' && i + 1 < n && sql[i + 1] == '-')
                {
                    end = sql.IndexOf('\n', i + 2);
                    end = end < 0 ? n : end + 1;
                }
                else if (c == '/' && i + 1 < n && sql[i + 1] == '*')
                {
                    end = sql.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    end = end < 0 ? n : end + 2;
                }
                else if (c == ':' && i + 1 < n && IsBindNameChar(sql[i + 1]))
                {
                    int j = i + 1;
                    while (j < n && IsBindNameChar(sql[j]))
                    {
                        j++;
                    }
                    string name = sql.Substring(i + 1, j - i - 1);
                    string key;
                    if (keyLookup.TryGetValue(name, out key))
                    {
                        int idx;
                        if (!indexOf.TryGetValue(key, out idx))
                        {
                            idx = keysOut.Count;
                            indexOf[key] = idx;
                            keysOut.Add(key);
                        }
                        sb.Append(':').Append(BIND_RENAME_PREFIX).Append(idx);
                    }
                    else
                    {
                        sb.Append(sql, i, j - i);
                    }
                    i = j;
                    continue;
                }

                if (end > i)
                {
                    sb.Append(sql, i, end - i);
                    i = end;
                }
                else
                {
                    if (c == ';')
                    {
                        hasSemicolon = true;
                    }
                    sb.Append(c);
                    i++;
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Cau co phai DML thuong (UPDATE/DELETE/INSERT/MERGE) khong, bo qua khoang trang va chu thich dau cau.
        /// </summary>
        private static bool IsPlainDml(string sql)
        {
            int n = sql.Length;
            int i = 0;
            while (i < n)
            {
                if (char.IsWhiteSpace(sql[i]))
                {
                    i++;
                }
                else if (sql[i] == '-' && i + 1 < n && sql[i + 1] == '-')
                {
                    int e = sql.IndexOf('\n', i + 2);
                    i = e < 0 ? n : e + 1;
                }
                else if (sql[i] == '/' && i + 1 < n && sql[i + 1] == '*')
                {
                    int e = sql.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = e < 0 ? n : e + 2;
                }
                else
                {
                    break;
                }
            }
            int start = i;
            while (i < n && char.IsLetter(sql[i]))
            {
                i++;
            }
            string word = sql.Substring(start, i - start).ToUpperInvariant();
            return word == "UPDATE" || word == "DELETE" || word == "INSERT" || word == "MERGE";
        }

        private static bool IsBindNameChar(char c)
        {
            return char.IsLetterOrDigit(c) || c == '_' || c == '$' || c == '#';
        }

        public bool Execute(string sql, Dictionary<string, object> parameters)
        {
            bool result = false;
            try
            {
                if (!String.IsNullOrEmpty(sql))
                {
                    using (var ctx = new AppContext())
                    {
                        List<DbParameter> dbParams = new List<DbParameter>();

                        if (parameters != null)
                        {
                            foreach (var p in parameters)
                            {
                                var dbParam = ctx.Database.Connection.CreateCommand().CreateParameter();
                                dbParam.ParameterName = ":" + p.Key; // Oracle cần :
                                dbParam.Value = p.Value ?? DBNull.Value;
                                dbParams.Add(dbParam);
                            }
                        }

                        ctx.Database.ExecuteSqlCommand(sql, dbParams.ToArray());
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                result = false;
            }
            return result;
        }

        public bool Insert<T>(List<T> input)
        {
            bool result = false;
            try
            {
                PropertyInfo[] properties = typeof(T).GetProperties();
                if (input != null && input.Count > 0 && properties != null && properties.Length > 0)
                {
                    List<string> sqls = new List<string>();
                    foreach (T data in input)
                    {
                        AppCreatorDecorator.Set<T>(data);
                        CreatorDecorator.Set<T>(data, Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
                        GroupCodeDecorator.Set<T>(data, Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode());
                        DummyDecorator.Set<T>(data);
                        IsActiveDecorator.Set<T>(data);
                        IsDeleteDecorator.Set<T>(data);

                        string tableName = typeof(T).Name;
                        string nameStr = "";
                        string valueStr = "";
                        foreach (PropertyInfo p in properties)
                        {
                            if (p.Name != "ID" && !p.Name.StartsWith("VIR_") && (p.GetAccessors() == null || !p.GetAccessors()[0].IsVirtual))
                            {
                                nameStr = nameStr + string.Format("{0},", p.Name);
                                if (p.GetValue(data) == null)
                                {
                                    valueStr = valueStr + string.Format("NULL,");
                                }
                                else if (p.PropertyType == typeof(string) || p.PropertyType == typeof(String))
                                {
                                    valueStr = valueStr + string.Format("'{0}',", p.GetValue(data));
                                }
                                else
                                {
                                    valueStr = valueStr + string.Format("{0},", p.GetValue(data));
                                }
                            }
                        }
                        nameStr = nameStr.Substring(0, nameStr.Length - 1);
                        valueStr = valueStr.Substring(0, valueStr.Length - 1);

                        string sql = string.Format("INSERT /*+ APPEND */ INTO {0} ({1}) VALUES ({2})", tableName, nameStr, valueStr);
                        sqls.Add(sql);
                    }
                    if (IsNotNullOrEmpty(sqls))
                    {
                        return this.Execute(sqls);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<RAW> GetSql<RAW>(string sql, params object[] parameters)
        {
            List<RAW> result = null;
            try
            {
                if (!String.IsNullOrEmpty(sql))
                {
                    using (var ctx = new AppContext())
                    {
                        result = ctx.Database.SqlQuery<RAW>(sql, parameters).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                result = null;
            }
            return result;
        }

        public RAW GetSqlSingle<RAW>(string sql, params object[] parameters)
        {
            RAW result = default(RAW);
            try
            {
                if (!String.IsNullOrEmpty(sql))
                {
                    using (var ctx = new AppContext())
                    {
                        result = ctx.Database.SqlQuery<RAW>(sql, parameters).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                LogSystem.Error(ex);
                result = default(RAW);
            }
            return result;
        }

        public List<RAW> GetSql<RAW>(string sql, Dictionary<string, object> parameters)
        {
            List<RAW> result = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(sql))
                {
                    using (var ctx = new AppContext())
                    {
                        List<DbParameter> dbParams = new List<DbParameter>();

                        if (parameters != null)
                        {
                            foreach (var p in parameters)
                            {
                                var dbParam = ctx.Database.Connection.CreateCommand().CreateParameter();
                                dbParam.ParameterName = ":" + p.Key; // Oracle cần :
                                dbParam.Value = p.Value ?? DBNull.Value;
                                dbParams.Add(dbParam);
                            }
                        }

                        result = ctx.Database.SqlQuery<RAW>(sql, dbParams.ToArray()).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                result = null;
            }

            return result;
        }

        public RAW GetSqlSingle<RAW>(string sql, Dictionary<string, object> parameters)
        {
            try
            {
                using (var ctx = new AppContext())
                {
                    List<DbParameter> dbParams = new List<DbParameter>();

                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            var dbParam = ctx.Database.Connection.CreateCommand().CreateParameter();
                            dbParam.ParameterName = ":" + p.Key;
                            dbParam.Value = p.Value ?? DBNull.Value;
                            dbParams.Add(dbParam);
                        }
                    }

                    return ctx.Database.SqlQuery<RAW>(sql, dbParams.ToArray()).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogSystem.Error("sql: " + sql + LogUtil.TraceData("parameters:", parameters));
                return default(RAW);
            }
        }

        /// <summary>
        /// Tra ve chuoi string co dang: IN (id1, id2, ...) or IN (id1001, id1002, ...)
        /// Luu y: trong menh de IN ko qua 1000 phan tu
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public string AddInClause(List<long> elements, string query, string property)
        {
            string inClause;
            if (IsNotNullOrEmpty(elements))
            {
                inClause = "(" + property + " IN (";
                int size = elements.Count;
                int i = 0;
                do
                {
                    size--;
                    if (++i == MAX_IN_CLAUSE_SIZE)
                    {
                        inClause += elements[size] + ")";
                        if (size > 0)
                        {
                            inClause += " OR " + property + " IN (";
                        }
                        i = 0;
                    }
                    else
                    {
                        inClause += elements[size] + ",";
                    }
                } while (size > 0);
                inClause = inClause.Substring(0, inClause.Length - 1) + "))";
            }
            else
            {
                inClause = " 1 = 0 ";
            }
            return query.Replace(IN_ANCHOR, inClause);
        }

        /**
         * Bo sung menh de NOT IN trong cau truy van
         */
        public string AddNotInClause(List<long> elements, string query, string property)
        {
            string notInClause;

            if (IsNotNullOrEmpty(elements))
            {
                notInClause = "(" + property + " NOT IN (";
                int size = elements.Count;
                int i = 0;
                do
                {
                    size--;
                    if (++i == MAX_IN_CLAUSE_SIZE)
                    {
                        notInClause += elements[size] + ")";
                        if (size > 0)
                        {
                            notInClause += " AND " + property + " NOT IN (";
                        }
                        i = 0;
                    }
                    else
                    {
                        notInClause += elements[size] + ",";
                    }
                } while (size > 0);
                notInClause = notInClause.Substring(0, notInClause.Length - 1) + "))";
            }
            else
            {
                notInClause = " 1 = 1 ";
            }
            return query.Replace(IN_ANCHOR, notInClause);
        }

    }
}
