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

namespace MOS.MANAGER.HisSereServ.GetGpblStoreCode
{
    class HisSereServGetGpblStoreCode : BusinessBase
    {
        internal HisSereServGetGpblStoreCode()
            : base()
        {
            this.Init();
        }
        internal HisSereServGetGpblStoreCode(CommonParam param)
            : base(param)
        {
            this.Init();
        }
        private void Init()
        {
        }
        public bool Run(GpblStoreCodeSDO data, ref string resultData)
        {
            bool result = false;
            resultData = null;
            try
            {
                bool valid = true;
                if (valid)
                {
                    result = this.PathologicalAnatomyArchives(data, ref resultData);
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
        public bool PathologicalAnatomyArchives(GpblStoreCodeSDO data, ref string resultData)
        {
            resultData = null;
            try
            {
                string storedSql = "PKG_GPBL_STORE_CODE.PRO_GET";
                var dateValue = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.seedCodeTime);

                OracleParameter seedCodePar = new OracleParameter("P_SEED_CODE", OracleDbType.Varchar2, 500)
                {
                    Direction = ParameterDirection.Input,
                    Value = data.seedCode
                };
                OracleParameter seedCodeTimePar = new OracleParameter("P_SEED_CODE_TIME", OracleDbType.Date)
                {
                    Direction = ParameterDirection.Input,
                    Value = dateValue ?? (object)DBNull.Value
                };
                OracleParameter formatOptionPar = new OracleParameter("P_FORMAT_OPTION", OracleDbType.Long)
                {
                    Direction = ParameterDirection.Input,
                    Value = data.formatOption
                };
                OracleParameter resultPar = new OracleParameter("P_STORE_CODE", OracleDbType.Varchar2, 1000)
                {
                    Direction = ParameterDirection.Output
                };

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(OutputHandler, ref resultHolder, storedSql, seedCodePar, seedCodeTimePar, formatOptionPar, resultPar))
                {
                    resultData = (string)resultHolder;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                return false;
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
                    string raw = outputParam.Value.ToString();
                    resultHolder = !Constant.DB_NULL_STR.Equals(raw) ? raw.Trim() : null;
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
