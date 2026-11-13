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
        internal HIS_SURG_QUOTA GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSurgQuotaFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SURG_QUOTA GetByCode(string code, HisSurgQuotaFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDAO.GetByCode(code, filter.Query());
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
