using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceExclusive
{
    partial class HisServiceExclusiveGet : BusinessBase
    {
        internal HisServiceExclusiveGet()
            : base()
        {

        }

        internal HisServiceExclusiveGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERVICE_EXCLUSIVE> Get(HisServiceExclusiveFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceExclusiveDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_EXCLUSIVE GetById(long id)
        {
            try
            {
                return GetById(id, new HisServiceExclusiveFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_EXCLUSIVE GetById(long id, HisServiceExclusiveFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceExclusiveDAO.GetById(id, filter.Query());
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
