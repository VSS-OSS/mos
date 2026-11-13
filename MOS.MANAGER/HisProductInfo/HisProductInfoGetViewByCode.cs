using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProductInfo
{
    partial class HisProductInfoGet : BusinessBase
    {
        internal V_HIS_PRODUCT_INFO GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisProductInfoViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PRODUCT_INFO GetViewByCode(string code, HisProductInfoViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProductInfoDAO.GetViewByCode(code, filter.Query());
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
