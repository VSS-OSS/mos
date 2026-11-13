using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisIcdSkinPathology
{
    public partial class HisIcdSkinPathologyDAO : EntityBase
    {
        public HIS_ICD_SKIN_PATHOLOGY GetByCode(string code, HisIcdSkinPathologySO search)
        {
            HIS_ICD_SKIN_PATHOLOGY result = null;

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

        public Dictionary<string, HIS_ICD_SKIN_PATHOLOGY> GetDicByCode(HisIcdSkinPathologySO search, CommonParam param)
        {
            Dictionary<string, HIS_ICD_SKIN_PATHOLOGY> result = new Dictionary<string, HIS_ICD_SKIN_PATHOLOGY>();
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
