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
        internal HisSurgQuotaDetailGet()
            : base()
        {

        }

        internal HisSurgQuotaDetailGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SURG_QUOTA_DETAIL> Get(HisSurgQuotaDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDetailDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SURG_QUOTA_DETAIL GetById(long id)
        {
            try
            {
                return GetById(id, new HisSurgQuotaDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SURG_QUOTA_DETAIL GetById(long id, HisSurgQuotaDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDetailDAO.GetById(id, filter.Query());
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
