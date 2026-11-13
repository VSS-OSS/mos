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
        internal HIS_REGIMEN_TEMP GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisRegimenTempFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_REGIMEN_TEMP GetByCode(string code, HisRegimenTempFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTempDAO.GetByCode(code, filter.Query());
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
