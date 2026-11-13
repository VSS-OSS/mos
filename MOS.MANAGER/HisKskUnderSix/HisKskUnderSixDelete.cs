using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskUnderSix
{
    partial class HisKskUnderSixDelete : BusinessBase
    {
        internal HisKskUnderSixDelete()
            : base()
        {

        }

        internal HisKskUnderSixDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_KSK_UNDER_SIX data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskUnderSixCheck checker = new HisKskUnderSixCheck(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_UNDER_SIX raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisKskUnderSixDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_KSK_UNDER_SIX> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskUnderSixCheck checker = new HisKskUnderSixCheck(param);
                List<HIS_KSK_UNDER_SIX> listRaw = new List<HIS_KSK_UNDER_SIX>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisKskUnderSixDAO.DeleteList(listData);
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
