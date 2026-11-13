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
        internal V_HIS_REGIMEN_TUBERCULOSIS GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisRegimenTuberculosisViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_REGIMEN_TUBERCULOSIS GetViewByCode(string code, HisRegimenTuberculosisViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTuberculosisDAO.GetViewByCode(code, filter.Query());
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
