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
        internal HIS_ICD_SKIN_PATHOLOGY GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisIcdSkinPathologyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ICD_SKIN_PATHOLOGY GetByCode(string code, HisIcdSkinPathologyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisIcdSkinPathologyDAO.GetByCode(code, filter.Query());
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
