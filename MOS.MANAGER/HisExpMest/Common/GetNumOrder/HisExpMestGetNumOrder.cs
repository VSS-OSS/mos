using Hl7.FhirPath.Sprache;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Common.GetNumOrder
{
    class HisExpMestGetNumOrder : BusinessBase
    {
        internal HisExpMestGetNumOrder()
            : base()
        {
        }
        internal HisExpMestGetNumOrder(CommonParam param)
            : base(param)
        {
        }

        public long? Run(ExpMestGetNumOrderSDO data)
        {
            long? resultData = null;
            try
            {
                bool valid = true;
                if (valid)
                {
                    resultData = this.GetNumOrder(data);
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                resultData = null;
            }
            return resultData;
        }
        public long? GetNumOrder(ExpMestGetNumOrderSDO data)
        {
            long? resultData = null;
            try
            {
                string storedSql = "PKG_CREATE_EXP_MEST_NUM_ORDER.PRO_GET";

                OracleParameter datePar = new OracleParameter("P_DATE", OracleDbType.Long)
                {
                    Direction = ParameterDirection.Input,
                    Value = data.date
                };
                OracleParameter areaPar = new OracleParameter("P_AREA_ID", OracleDbType.Long)
                {
                    Direction = ParameterDirection.Input,
                    Value = data.areaId
                };
                OracleParameter resultPar = new OracleParameter("P_NUM_ORDER", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Output
                };

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(OutputHandler, ref resultHolder, storedSql, datePar, areaPar, resultPar))
                {
                    resultData = (long?)resultHolder;
                    return resultData;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                return null;
            }
        }

        //Xu ly ket qua tra ve khi goi procedure
        private static void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                // Lấy tham số output (thường là cuối cùng)
                var outputParam = parameters[parameters.Length - 1];
                if (outputParam != null && outputParam.Value != null && outputParam.Value != DBNull.Value)
                {
                    long raw = long.Parse(outputParam.Value.ToString());
                    resultHolder = raw;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
        private void Rollback()
        {
        }
    }
}
