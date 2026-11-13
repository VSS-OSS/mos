using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisPackage
{
    class HisPackageGetSql : BusinessBase
    {
        internal HisPackageGetSql()
            : base()
        {

        }

        internal HisPackageGetSql(CommonParam param)
            : base(param)
        {

        }

        internal List<HisPackageCounterSDO> GetCounter(HisPackageCounterFilter filter)
        {
            List<HisPackageCounterSDO> result = null;
            try
            {
                long intructionDateLong = 0;

                // Rule chọn ngày
                if (filter.INTRUCTION_DATE.HasValue)
                {
                    intructionDateLong = filter.INTRUCTION_DATE.Value;
                }
                else
                {
                    intructionDateLong = Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                }

                StringBuilder sb = new StringBuilder();

                sb.Append("WITH DISTINCT_REQ AS ( ");
                sb.Append("    SELECT PACKAGE_ID ");
                sb.Append("    FROM HIS_SERVICE_REQ ");
                sb.Append("    WHERE INTRUCTION_DATE = :param1 ");
                sb.Append("      AND PACKAGE_ID IS NOT NULL ");
                sb.Append("      AND NVL(IS_DELETE, 0) = 0 ");
                sb.Append("    GROUP BY PACKAGE_ID, ASSIGN_TURN_CODE ");
                sb.Append(") ");
                sb.Append("SELECT P.*, NVL(RQ.TOTAL_PACKAGE_USED, 0) AS TOTAL_PACKAGE_USED ");
                sb.Append("FROM HIS_PACKAGE P ");
                sb.Append("LEFT JOIN ( ");
                sb.Append("    SELECT PACKAGE_ID, COUNT(*) AS TOTAL_PACKAGE_USED ");
                sb.Append("    FROM DISTINCT_REQ ");
                sb.Append("    GROUP BY PACKAGE_ID ");
                sb.Append(") RQ ON P.ID = RQ.PACKAGE_ID ");


                result = DAOWorker.SqlDAO.GetSql<HisPackageCounterSDO>(sb.ToString(), intructionDateLong);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }
    }
}
