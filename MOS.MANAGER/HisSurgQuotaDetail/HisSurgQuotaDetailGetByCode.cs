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
        internal HIS_SURG_QUOTA_DETAIL GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSurgQuotaDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SURG_QUOTA_DETAIL GetByCode(string code, HisSurgQuotaDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDetailDAO.GetByCode(code, filter.Query());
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
