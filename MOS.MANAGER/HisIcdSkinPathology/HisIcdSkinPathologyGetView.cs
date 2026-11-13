using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyGet : BusinessBase
    {
        internal List<V_HIS_ICD_SKIN_PATHOLOGY> GetView(HisIcdSkinPathologyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisIcdSkinPathologyDAO.GetView(filter.Query(), param);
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
