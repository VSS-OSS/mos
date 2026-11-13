using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSurgQuota
{
    partial class HisSurgQuotaDelete : BusinessBase
    {
        internal HisSurgQuotaDelete()
            : base()
        {

        }

        internal HisSurgQuotaDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SURG_QUOTA data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSurgQuotaCheck checker = new HisSurgQuotaCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SURG_QUOTA raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSurgQuotaDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SURG_QUOTA> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSurgQuotaCheck checker = new HisSurgQuotaCheck(param);
                List<HIS_SURG_QUOTA> listRaw = new List<HIS_SURG_QUOTA>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSurgQuotaDAO.DeleteList(listData);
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
