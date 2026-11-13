using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisStockDataError
{
    partial class HisStockDataErrorDelete : BusinessBase
    {
        internal HisStockDataErrorDelete()
            : base()
        {

        }

        internal HisStockDataErrorDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_STOCK_DATA_ERROR data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisStockDataErrorCheck checker = new HisStockDataErrorCheck(param);
                valid = valid && IsNotNull(data);
                HIS_STOCK_DATA_ERROR raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisStockDataErrorDAO.Delete(data);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool DeleteList(List<HIS_STOCK_DATA_ERROR> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisStockDataErrorCheck checker = new HisStockDataErrorCheck(param);
                List<HIS_STOCK_DATA_ERROR> listRaw = new List<HIS_STOCK_DATA_ERROR>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisStockDataErrorDAO.DeleteList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
