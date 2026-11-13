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
        internal V_HIS_MIMS_ALLERGY_MAPPING GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisMimsAllergyMappingViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_MIMS_ALLERGY_MAPPING GetViewByCode(string code, HisMimsAllergyMappingViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsAllergyMappingDAO.GetViewByCode(code, filter.Query());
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
