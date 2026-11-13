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
        internal V_HIS_ICD_SKIN_PATHOLOGY GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisIcdSkinPathologyViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_ICD_SKIN_PATHOLOGY GetViewByCode(string code, HisIcdSkinPathologyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisIcdSkinPathologyDAO.GetViewByCode(code, filter.Query());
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
