using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProcessingLock
{
    partial class HisProcessingLockGet : BusinessBase
    {
        internal HisProcessingLockGet()
            : base()
        {

        }

        internal HisProcessingLockGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PROCESSING_LOCK> Get(HisProcessingLockFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProcessingLockDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PROCESSING_LOCK GetById(long id)
        {
            try
            {
                return GetById(id, new HisProcessingLockFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PROCESSING_LOCK GetById(long id, HisProcessingLockFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProcessingLockDAO.GetById(id, filter.Query());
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
