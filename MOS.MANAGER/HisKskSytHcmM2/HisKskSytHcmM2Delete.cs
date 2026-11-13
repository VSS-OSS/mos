using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Delete : BusinessBase
    {
        internal HisKskSytHcmM2Delete()
            : base()
        {

        }

        internal HisKskSytHcmM2Delete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_KSK_SYT_HCM_M2 data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmM2Check checker = new HisKskSytHcmM2Check(param);
                valid = valid && IsNotNull(data);
                HIS_KSK_SYT_HCM_M2 raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisKskSytHcmM2DAO.Delete(data);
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

        internal bool DeleteList(List<HIS_KSK_SYT_HCM_M2> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmM2Check checker = new HisKskSytHcmM2Check(param);
                List<HIS_KSK_SYT_HCM_M2> listRaw = new List<HIS_KSK_SYT_HCM_M2>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisKskSytHcmM2DAO.DeleteList(listData);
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
