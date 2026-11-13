using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisGet : BusinessBase
    {
        internal HIS_REGIMEN_TUBERCULOSIS GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisRegimenTuberculosisFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_REGIMEN_TUBERCULOSIS GetByCode(string code, HisRegimenTuberculosisFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTuberculosisDAO.GetByCode(code, filter.Query());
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
