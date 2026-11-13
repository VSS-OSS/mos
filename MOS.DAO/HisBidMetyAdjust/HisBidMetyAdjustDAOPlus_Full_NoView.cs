using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBidMetyAdjust
{
    public partial class HisBidMetyAdjustDAO : EntityBase
    {
        public HIS_BID_METY_ADJUST GetByCode(string code, HisBidMetyAdjustSO search)
        {
            HIS_BID_METY_ADJUST result = null;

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

        public Dictionary<string, HIS_BID_METY_ADJUST> GetDicByCode(HisBidMetyAdjustSO search, CommonParam param)
        {
            Dictionary<string, HIS_BID_METY_ADJUST> result = new Dictionary<string, HIS_BID_METY_ADJUST>();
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
