using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSurgQuotaDetail
{
    public partial class HisSurgQuotaDetailDAO : EntityBase
    {
        public HIS_SURG_QUOTA_DETAIL GetByCode(string code, HisSurgQuotaDetailSO search)
        {
            HIS_SURG_QUOTA_DETAIL result = null;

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

        public Dictionary<string, HIS_SURG_QUOTA_DETAIL> GetDicByCode(HisSurgQuotaDetailSO search, CommonParam param)
        {
            Dictionary<string, HIS_SURG_QUOTA_DETAIL> result = new Dictionary<string, HIS_SURG_QUOTA_DETAIL>();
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
