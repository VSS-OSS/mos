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
        internal HisStockDataErrorGet()
            : base()
        {

        }

        internal HisStockDataErrorGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_STOCK_DATA_ERROR> Get(HisStockDataErrorFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisStockDataErrorDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_STOCK_DATA_ERROR GetById(long id)
        {
            try
            {
                return GetById(id, new HisStockDataErrorFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_STOCK_DATA_ERROR GetById(long id, HisStockDataErrorFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisStockDataErrorDAO.GetById(id, filter.Query());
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
