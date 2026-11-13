using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidForm
{
    partial class HisBidFormGet : BusinessBase
    {
        internal HIS_BID_FORM GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisBidFormFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_FORM GetByCode(string code, HisBidFormFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidFormDAO.GetByCode(code, filter.Query());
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
