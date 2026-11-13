using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsAllergyMapping
{
    public partial class HisMimsAllergyMappingDAO : EntityBase
    {
        public HIS_MIMS_ALLERGY_MAPPING GetByCode(string code, HisMimsAllergyMappingSO search)
        {
            HIS_MIMS_ALLERGY_MAPPING result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public Dictionary<string, HIS_MIMS_ALLERGY_MAPPING> GetDicByCode(HisMimsAllergyMappingSO search, CommonParam param)
        {
            Dictionary<string, HIS_MIMS_ALLERGY_MAPPING> result = new Dictionary<string, HIS_MIMS_ALLERGY_MAPPING>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {

            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
