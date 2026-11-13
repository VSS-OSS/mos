using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.GetNextStoreBordereauCode
{
    class GetNextStoreBordereauCodeProcessor : GetBase
    {
        internal GetNextStoreBordereauCodeProcessor()
            : base()
        {
        }

        internal GetNextStoreBordereauCodeProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(GetStoreBordereauCodeSDO data, ref StoreBordereauCodeResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                string nextStoreBordereauCode = null;
                HIS_TREATMENT treatment = null;
                GetNextStoreBordereauCodeCheck checker = new GetNextStoreBordereauCodeCheck(param);
                HisTreatmentCheck treatChecker = new HisTreatmentCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && treatChecker.VerifyId(data.TreatmentId, ref treatment);
                if (valid)
                {
                    string seedCode = BordereauSeedCodeGenerator.GetBordereauSeedCode(treatment, data.StoreBordereauTime);//Tạo mã sinh mã lưu trữ bảng kê

                    List<object> listParam = new List<object>();
                    StringBuilder sbSql = new StringBuilder("SELECT MAX(TO_NUMBER(");
                    sbSql.Append("REPLACE(STORE_BORDEREAU_CODE,:param1, ''))) ");
                    listParam.Add(seedCode);
                    sbSql.Append("FROM HIS_TREATMENT WHERE STORE_BORDEREAU_SEED_CODE = :param2 ");
                    listParam.Add(seedCode);
                    sbSql.Append("AND STORE_BORDEREAU_CODE IS NOT NULL");

                    LogSystem.Debug("storeBordereauCode: " + sbSql.ToString());
                    decimal? storeBordereauCode = DAOWorker.SqlDAO.GetSqlSingle<decimal?>(sbSql.ToString(), listParam.ToArray());
                    if (storeBordereauCode.HasValue)
                    {
                        int lastNumber = Convert.ToInt32(storeBordereauCode.Value) + 1;
                        string nextNumber = lastNumber.ToString();
                        nextStoreBordereauCode = string.Format("{0:00000}", Convert.ToInt64(nextNumber));
                    }
                    else
                    {
                        nextStoreBordereauCode = string.Format("{0:00000}", 1);
                    }
                    long? numOrder = null;
                    string bordereauCode = null;
                    if (!string.IsNullOrWhiteSpace(nextStoreBordereauCode))
                    {
                        numOrder = Convert.ToInt64(nextStoreBordereauCode);
                        if (numOrder.HasValue)
                        {
                            bordereauCode = BordereauCodeGenerator.GetBordereauCode(seedCode, numOrder.Value);
                        }
                    }

                    StoreBordereauCodeResultSDO sdo = new StoreBordereauCodeResultSDO();
                    sdo.StoreBordereauCode = bordereauCode;
                    sdo.StoreBordereauSeedCode = seedCode;

                    resultData = sdo;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
