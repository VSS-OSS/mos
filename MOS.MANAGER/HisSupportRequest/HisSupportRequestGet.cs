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
        internal HisSupportRequestGet()
            : base()
        {

        }

        internal HisSupportRequestGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SUPPORT_REQUEST> Get(HisSupportRequestFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST GetById(long id)
        {
            try
            {
                return GetById(id, new HisSupportRequestFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST GetById(long id, HisSupportRequestFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestDAO.GetById(id, filter.Query());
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
