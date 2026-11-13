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
        internal V_HIS_BID_FORM GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisBidFormViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_BID_FORM GetViewByCode(string code, HisBidFormViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidFormDAO.GetViewByCode(code, filter.Query());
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
