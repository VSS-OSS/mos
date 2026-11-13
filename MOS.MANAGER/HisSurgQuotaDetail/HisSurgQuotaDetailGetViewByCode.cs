using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailGet : BusinessBase
    {
        internal V_HIS_SURG_QUOTA_DETAIL GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSurgQuotaDetailViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SURG_QUOTA_DETAIL GetViewByCode(string code, HisSurgQuotaDetailViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDetailDAO.GetViewByCode(code, filter.Query());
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
