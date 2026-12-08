using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.DAO.Sql
{
    public partial class SqlDAO : EntityBase
    {
        private SqlExecute SqlWorker
        {
            get
            {
                return (SqlExecute)Worker.Get<SqlExecute>();
            }
        }

        private SqlExecuteUnmanaged SqlUnmanagedWorker
        {
            get
            {
                return (SqlExecuteUnmanaged)Worker.Get<SqlExecuteUnmanaged>();
            }
        }

        public bool ExecuteStored(ParamHandler paramHandler, ref object resultHolder, string sql, params Oracle.ManagedDataAccess.Client.OracleParameter[] parameters)
        {
            bool result = false;
            try
            {
                result = SqlWorker.ExecuteStored(paramHandler, ref resultHolder, sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            finally
            {
                if (parameters != null & parameters.Length > 0)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        if (parameters[i] != null)
                        {
                            parameters[i].Dispose();
                        }
                    }
                }
            }
            return result;
        }

        public bool ExecuteStoredUnmanaged(ResultHandler resultHandler, ref object resultHolder, string sql, params Oracle.DataAccess.Client.OracleParameter[] parameters)
        {
            bool result = false;
            try
            {
                result = SqlUnmanagedWorker.ExecuteStored(resultHandler, ref resultHolder, sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            finally
            {
                if (parameters != null & parameters.Length > 0)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        if (parameters[i] != null)
                        {
                            parameters[i].Dispose();
                        }
                    }
                }
            }
            return result;
        }

        public bool ExecuteStoredUnmanagedNonQuery(ResultHandler resultHandler, ref object resultHolder, string sql, params Oracle.DataAccess.Client.OracleParameter[] parameters)
        {
            bool result = false;
            try
            {
                result = SqlUnmanagedWorker.ExecuteStoredNonQuery(resultHandler, ref resultHolder, sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            finally
            {
                if (parameters != null & parameters.Length > 0)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        if (parameters[i] != null)
                        {
                            parameters[i].Dispose();
                        }
                    }
                }
            }
            return result;
        }

        public bool Execute(string sql, params object[] parameters)
        {
            bool result = false;
            try
            {
                result = SqlWorker.Execute(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public int ExecuteWithCount(string sql, params object[] parameters)
        {
            int result = -1;
            try
            {
                result = SqlWorker.ExecuteWithCount(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = -1;
            }
            return result;
        }

        public bool Execute(List<string> sqls)
        {
            bool result = false;
            try
            {
                result = SqlWorker.Execute(sqls);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Execute(List<string> sqls, params object[] parameters)
        {
            bool result = false;
            try
            {
                result = SqlWorker.Execute(sqls, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Execute(List<string> sqls, Dictionary<string, object> parameters)
        {
            bool result = false;
            try
            {
                result = SqlWorker.Execute(sqls, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Execute(string sql, Dictionary<string, object> parameters)
        {
            bool result = false;
            try
            {
                result = SqlWorker.Execute(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Insert<T>(List<T> input)
        {
            bool result = false;
            try
            {
                result = SqlWorker.Insert(input);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<RAW> GetSql<RAW>(string sql, params object[] parameters)
        {
            List<RAW> result = new List<RAW>();

            try
            {
                result = SqlWorker.GetSql<RAW>(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public RAW GetSqlSingle<RAW>(string sql, params object[] parameters)
        {
            RAW result = default(RAW);

            try
            {
                result = SqlWorker.GetSqlSingle<RAW>(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = default(RAW);
            }

            return result;
        }

        public List<RAW> GetSql<RAW>(string sql, Dictionary<string, object> parameters)
        {
            List<RAW> result = new List<RAW>();

            try
            {
                result = SqlWorker.GetSql<RAW>(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public RAW GetSqlSingle<RAW>(string sql, Dictionary<string, object> parameters)
        {
            RAW result = default(RAW);

            try
            {
                result = SqlWorker.GetSqlSingle<RAW>(sql, parameters);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = default(RAW);
            }

            return result;
        }

        /// <summary>
        /// Tra ve chuoi string co dang: IN (id1, id2, ...) or IN (id1001, id1002, ...)
        /// Luu y: trong menh de IN ko qua 1000 phan tu
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [System.Obsolete("Noi suy gia tri vao SQL, khong bind. Dung SqlBind.AddIn (MOS.MANAGER.Base) + overload Dictionary")] //dot 4 sql bind: danh dau helper cu
        public string AddInClause(List<long> elements, string query, string property)
        {
            return SqlWorker.AddInClause(elements, query, property);
        }

        /**
         * Bo sung menh de NOT IN trong cau truy van
         */
        [System.Obsolete("Noi suy gia tri vao SQL, khong bind. Dung SqlBind.AddNotIn (MOS.MANAGER.Base) + overload Dictionary")] //dot 4 sql bind: danh dau helper cu
        public string AddNotInClause(List<long> elements, string query, string property)
        {
            return SqlWorker.AddNotInClause(elements, query, property);
        }

        /// <summary>
        /// Tra ve chuoi string co dang: IN (id1, id2, ...) or IN (id1001, id1002, ...)
        /// Luu y: trong menh de IN ko qua 1000 phan tu
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public void BuildInClause<T>(SqlBuildResult query, string col, string prefix, List<T> elements, T fillerValue = default(T))
        {
            SqlHelper.BuildInClause(query, col, prefix, elements, fillerValue);
        }

        /**
         * Bo sung menh de NOT IN trong cau truy van
         */
        public void BuildNotInClause<T>(SqlBuildResult query, string col, string prefix, List<object> elements, Dictionary<string, object> parameters, T fillerValue)
        {
            SqlHelper.BuildNotInClause(query, col, prefix, elements, fillerValue);
        }

        public void AddParam(SqlBuildResult query, string condition, string paramName, object value)
        {
            SqlHelper.AddParam(query, condition, paramName, value);
        }

        public void AddExact(SqlBuildResult query, string condition, string value)
        {
            SqlHelper.AddExact(query, condition, value);
        }

        public void AddLocalParam(SqlBuildResult query, string paramName, object value)
        {
            SqlHelper.AddLocalParam(query, paramName, value);
        }

        public string LikeTerm(SqlBuildResult query, string col, string paramName, string keyword)
        {
            return SqlHelper.LikeTerm(query, col, paramName, keyword);
        }

        public void AddKeywordOr(SqlBuildResult query, string paramName, string keyword, params string[] columns)
        {
            SqlHelper.AddKeywordOr(query, paramName, keyword, columns);
        }
    }
}
