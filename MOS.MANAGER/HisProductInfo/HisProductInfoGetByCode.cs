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
        internal HIS_PRODUCT_INFO GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisProductInfoFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PRODUCT_INFO GetByCode(string code, HisProductInfoFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProductInfoDAO.GetByCode(code, filter.Query());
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
