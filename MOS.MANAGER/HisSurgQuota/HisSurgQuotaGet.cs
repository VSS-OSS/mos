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
        internal HisSurgQuotaGet()
            : base()
        {

        }

        internal HisSurgQuotaGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SURG_QUOTA> Get(HisSurgQuotaFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SURG_QUOTA GetById(long id)
        {
            try
            {
                return GetById(id, new HisSurgQuotaFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SURG_QUOTA GetById(long id, HisSurgQuotaFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDAO.GetById(id, filter.Query());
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
