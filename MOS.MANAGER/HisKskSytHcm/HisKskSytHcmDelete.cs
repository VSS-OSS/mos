using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcm
{
    partial class HisKskSytHcmDelete : BusinessBase
    {
        internal HisKskSytHcmDelete()
            : base()
        {

        }

        internal HisKskSytHcmDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_KSK_SYT_HCM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYT_HCM raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisKskSytHcmDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_KSK_SYT_HCM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                List<HIS_KSK_SYT_HCM> listRaw = new List<HIS_KSK_SYT_HCM>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisKskSytHcmDAO.DeleteList(listData);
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
