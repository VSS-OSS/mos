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
        internal HIS_CARE_LEVEL GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisCareLevelFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CARE_LEVEL GetByCode(string code, HisCareLevelFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareLevelDAO.GetByCode(code, filter.Query());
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
