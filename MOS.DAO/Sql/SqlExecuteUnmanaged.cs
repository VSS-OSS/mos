using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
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
    public delegate void ResultHandler(ref object resultHolder, OracleDataReader dataReader, params OracleParameter[] pars);

    public partial class SqlExecuteUnmanaged : EntityBase
    {
        public bool ExecuteStored(ResultHandler resultHandler, ref object resultHolder, string storedProcedureSql, params OracleParameter[] parameters)
        {
            bool result = false;
            try
            {
                if (!String.IsNullOrEmpty(storedProcedureSql))
                {
                    using (var ctx = new UnmanagedAppContext())
                    {
                        OracleCommand cmd = (OracleCommand) ctx.Database.Connection.CreateCommand();
                        cmd.CommandText = storedProcedureSql;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddRange(parameters);

                        ctx.Database.Connection.Open();
                        //cmd.ExecuteNonQuery();
                        OracleDataReader dataReader = cmd.ExecuteReader();

                        resultHandler(ref resultHolder, dataReader, parameters);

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

        public bool ExecuteStoredNonQuery(ResultHandler resultHandler, ref object resultHolder, string storedProcedureSql, params OracleParameter[] parameters)
        {
            bool result = false;
            try
            {
                if (!String.IsNullOrEmpty(storedProcedureSql))
                {
                    using (var ctx = new UnmanagedAppContext())
                    {
                        var conn = ctx.Database.Connection;
                        if (conn.State != ConnectionState.Open) conn.Open();

                        using (OracleCommand cmd = (OracleCommand)conn.CreateCommand())
                        {
                            cmd.CommandText = storedProcedureSql;
                            cmd.CommandType = CommandType.StoredProcedure;
                            if (parameters != null) cmd.Parameters.AddRange(parameters);

                            // 1. Thực thi procedure
                            cmd.ExecuteNonQuery();

                            // 2. GỌI HANDLER NGAY TẠI ĐÂY (Khi connection vẫn đang Open)
                            resultHandler(ref resultHolder, null, parameters);

                            result = true;
                        }
                        // Sau khi thoát block using cmd và ctx, connection sẽ tự đóng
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

        public static OracleParameter CreateCursorParameter(string name)
        {
            OracleParameter prm = new OracleParameter(name, OracleDbType.RefCursor);
            prm.Direction = ParameterDirection.Output;
            return prm;
        }

        public static OracleParameter CreateCustomTypeArrayInputParameter<T>(string name, string oracleUDTName, T value, ParameterDirection direction) where T : IOracleCustomType, INullable
        {
            OracleParameter parameter = new OracleParameter();
            parameter.ParameterName = name;
            parameter.OracleDbType = OracleDbType.Array;
            parameter.Direction = direction;
            parameter.UdtTypeName = oracleUDTName;
            parameter.Value = value;
            return parameter;
        }
    }
}
