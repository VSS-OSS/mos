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
        internal HIS_MIMS_ALLERGY_MAPPING GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisMimsAllergyMappingFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_ALLERGY_MAPPING GetByCode(string code, HisMimsAllergyMappingFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsAllergyMappingDAO.GetByCode(code, filter.Query());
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
