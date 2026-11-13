using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    public partial class HisEcdsDiseaseCaseDAO : EntityBase
    {
        public HIS_ECDS_DISEASE_CASE GetByCode(string code, HisEcdsDiseaseCaseSO search)
        {
            HIS_ECDS_DISEASE_CASE result = null;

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

        public Dictionary<string, HIS_ECDS_DISEASE_CASE> GetDicByCode(HisEcdsDiseaseCaseSO search, CommonParam param)
        {
            Dictionary<string, HIS_ECDS_DISEASE_CASE> result = new Dictionary<string, HIS_ECDS_DISEASE_CASE>();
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
