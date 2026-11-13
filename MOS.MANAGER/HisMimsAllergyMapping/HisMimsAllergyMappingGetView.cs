using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingGet : BusinessBase
    {
        internal List<V_HIS_MIMS_ALLERGY_MAPPING> GetView(HisMimsAllergyMappingViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsAllergyMappingDAO.GetView(filter.Query(), param);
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
