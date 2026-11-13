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
        internal HisMimsAllergyMappingGet()
            : base()
        {

        }

        internal HisMimsAllergyMappingGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_MIMS_ALLERGY_MAPPING> Get(HisMimsAllergyMappingFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsAllergyMappingDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_ALLERGY_MAPPING GetById(long id)
        {
            try
            {
                return GetById(id, new HisMimsAllergyMappingFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_ALLERGY_MAPPING GetById(long id, HisMimsAllergyMappingFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsAllergyMappingDAO.GetById(id, filter.Query());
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
