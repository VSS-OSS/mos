using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTemp
{
    partial class HisRegimenTempGet : BusinessBase
    {
        internal V_HIS_REGIMEN_TEMP GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisRegimenTempViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_REGIMEN_TEMP GetViewByCode(string code, HisRegimenTempViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTempDAO.GetViewByCode(code, filter.Query());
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
