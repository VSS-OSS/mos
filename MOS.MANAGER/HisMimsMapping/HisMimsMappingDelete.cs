using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsMapping
{
    partial class HisMimsMappingDelete : BusinessBase
    {
        internal HisMimsMappingDelete()
            : base()
        {

        }

        internal HisMimsMappingDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_MIMS_MAPPING data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsMappingCheck checker = new HisMimsMappingCheck(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_MAPPING raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisMimsMappingDAO.Delete(data);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool DeleteList(List<HIS_MIMS_MAPPING> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsMappingCheck checker = new HisMimsMappingCheck(param);
                List<HIS_MIMS_MAPPING> listRaw = new List<HIS_MIMS_MAPPING>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisMimsMappingDAO.DeleteList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
