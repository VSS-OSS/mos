using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBankOauth
{
    partial class HisBankOauthDelete : BusinessBase
    {
        internal HisBankOauthDelete()
            : base()
        {

        }

        internal HisBankOauthDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_BANK_OAUTH data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBankOauthCheck checker = new HisBankOauthCheck(param);
                valid = valid && IsNotNull(data);
                HIS_BANK_OAUTH raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisBankOauthDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_BANK_OAUTH> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBankOauthCheck checker = new HisBankOauthCheck(param);
                List<HIS_BANK_OAUTH> listRaw = new List<HIS_BANK_OAUTH>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisBankOauthDAO.DeleteList(listData);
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
