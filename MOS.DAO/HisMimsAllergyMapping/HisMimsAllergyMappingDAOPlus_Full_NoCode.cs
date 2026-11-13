using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsAllergyMapping
{
    public partial class HisMimsAllergyMappingDAO : EntityBase
    {
        public List<V_HIS_MIMS_ALLERGY_MAPPING> GetView(HisMimsAllergyMappingSO search, CommonParam param)
        {
            List<V_HIS_MIMS_ALLERGY_MAPPING> result = new List<V_HIS_MIMS_ALLERGY_MAPPING>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public V_HIS_MIMS_ALLERGY_MAPPING GetViewById(long id, HisMimsAllergyMappingSO search)
        {
            V_HIS_MIMS_ALLERGY_MAPPING result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
    }
}
