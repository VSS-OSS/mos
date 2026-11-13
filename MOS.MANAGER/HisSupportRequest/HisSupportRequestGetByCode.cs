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
        internal HIS_SUPPORT_REQUEST GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSupportRequestFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST GetByCode(string code, HisSupportRequestFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestDAO.GetByCode(code, filter.Query());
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
