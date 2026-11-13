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
        internal List<V_HIS_REGIMEN_TUBERCULOSIS> GetView(HisRegimenTuberculosisViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTuberculosisDAO.GetView(filter.Query(), param);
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
