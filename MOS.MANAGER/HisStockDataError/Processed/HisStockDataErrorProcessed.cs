using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisStockDataError
{
    partial class HisStockDataErrorProcessed : BusinessBase
    {
        internal HisStockDataErrorProcessed()
            : base()
        {

        }

        internal HisStockDataErrorProcessed(CommonParam paramLock)
            : base(paramLock)
        {

        }

        internal bool IsProcessed(long id, ref HIS_STOCK_DATA_ERROR resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    HIS_STOCK_DATA_ERROR data = new HisStockDataErrorGet().GetById(id);
                    if (data != null)
                    {
                        data.IS_PROCESSED = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        result = DAOWorker.HisStockDataErrorDAO.Update(data);
                        resultData = result ? data : null;
                    }
                    else
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    }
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

        internal bool IsUnprocessed(long id, ref HIS_STOCK_DATA_ERROR resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    HIS_STOCK_DATA_ERROR data = new HisStockDataErrorGet().GetById(id);
                    if (data != null)
                    {
                        data.IS_PROCESSED = null;
                        result = DAOWorker.HisStockDataErrorDAO.Update(data);
                        resultData = result ? data : null;
                    }
                    else
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    }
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

        internal bool Scan()
        {
            bool result = false;
            try
            {
                string storedSql = "PKG_SCAN_STOCK_DATA_ERROR.PRO_SCAN";
                List<string> sqls = new List<string>(){storedSql};
                if (!DAOWorker.SqlDAO.Execute(sqls))
                {
                    throw new Exception("PKG_SCAN_STOCK_DATA_ERROR.PRO_SCAN thuc thi that bai");
                }
                result = true;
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
