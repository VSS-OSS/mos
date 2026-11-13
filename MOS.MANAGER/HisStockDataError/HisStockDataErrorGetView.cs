using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisStockDataError
{
    partial class HisStockDataErrorGet : BusinessBase
    {
        internal List<V_HIS_STOCK_DATA_ERROR> GetView(HisStockDataErrorViewFilterQuery filter)
        {
            try
            {
                if (filter.GET_LASTEST_DATE.HasValue && filter.GET_LASTEST_DATE.Value)
                {
                    string sql = "SELECT MAX(CREATE_TIME) FROM HIS_STOCK_DATA_ERROR";
                    long? createtime = MANAGER.Base.DAOWorker.SqlDAO.GetSqlSingle<long?>(sql);
                    if (createtime.HasValue)
                    {
                        DateTime create = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(createtime.Value).Value;
                        filter.CREATE_DATE = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(create.Date);
                    }
                }
                return DAOWorker.HisStockDataErrorDAO.GetView(filter.Query(), param);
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
