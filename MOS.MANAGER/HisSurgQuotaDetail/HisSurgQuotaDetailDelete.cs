using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailDelete : BusinessBase
    {
        internal HisSurgQuotaDetailDelete()
            : base()
        {

        }

        internal HisSurgQuotaDetailDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SURG_QUOTA_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSurgQuotaDetailCheck checker = new HisSurgQuotaDetailCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SURG_QUOTA_DETAIL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSurgQuotaDetailDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SURG_QUOTA_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSurgQuotaDetailCheck checker = new HisSurgQuotaDetailCheck(param);
                List<HIS_SURG_QUOTA_DETAIL> listRaw = new List<HIS_SURG_QUOTA_DETAIL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSurgQuotaDetailDAO.DeleteList(listData);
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
