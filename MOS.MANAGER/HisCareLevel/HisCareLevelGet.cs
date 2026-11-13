using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareLevel
{
    partial class HisCareLevelGet : BusinessBase
    {
        internal HisCareLevelGet()
            : base()
        {

        }

        internal HisCareLevelGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CARE_LEVEL> Get(HisCareLevelFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareLevelDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CARE_LEVEL GetById(long id)
        {
            try
            {
                return GetById(id, new HisCareLevelFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CARE_LEVEL GetById(long id, HisCareLevelFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareLevelDAO.GetById(id, filter.Query());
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
