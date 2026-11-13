using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuota
{
    partial class HisSurgQuotaGet : BusinessBase
    {
        internal V_HIS_SURG_QUOTA GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSurgQuotaViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SURG_QUOTA GetViewByCode(string code, HisSurgQuotaViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDAO.GetViewByCode(code, filter.Query());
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
