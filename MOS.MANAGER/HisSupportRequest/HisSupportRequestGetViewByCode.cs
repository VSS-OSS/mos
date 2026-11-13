using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    partial class HisSupportRequestGet : BusinessBase
    {
        internal V_HIS_SUPPORT_REQUEST GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSupportRequestViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SUPPORT_REQUEST GetViewByCode(string code, HisSupportRequestViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestDAO.GetViewByCode(code, filter.Query());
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
