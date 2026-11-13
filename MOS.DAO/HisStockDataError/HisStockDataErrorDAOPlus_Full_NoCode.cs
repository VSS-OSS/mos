using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisStockDataError
{
    public partial class HisStockDataErrorDAO : EntityBase
    {
        public List<V_HIS_STOCK_DATA_ERROR> GetView(HisStockDataErrorSO search, CommonParam param)
        {
            List<V_HIS_STOCK_DATA_ERROR> result = new List<V_HIS_STOCK_DATA_ERROR>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public V_HIS_STOCK_DATA_ERROR GetViewById(long id, HisStockDataErrorSO search)
        {
            V_HIS_STOCK_DATA_ERROR result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
    }
}
