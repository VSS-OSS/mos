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
        internal V_HIS_CARE_LEVEL GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisCareLevelViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CARE_LEVEL GetViewByCode(string code, HisCareLevelViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareLevelDAO.GetViewByCode(code, filter.Query());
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
