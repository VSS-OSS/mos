using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogGet : BusinessBase
    {
        internal HisMimsInteractionLogGet()
            : base()
        {

        }

        internal HisMimsInteractionLogGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_MIMS_INTERACTION_LOG> Get(HisMimsInteractionLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsInteractionLogDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_INTERACTION_LOG GetById(long id)
        {
            try
            {
                return GetById(id, new HisMimsInteractionLogFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_INTERACTION_LOG GetById(long id, HisMimsInteractionLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsInteractionLogDAO.GetById(id, filter.Query());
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
