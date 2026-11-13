using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyDelete : BusinessBase
    {
        internal HisServiceDefaultPatyDelete()
            : base()
        {

        }

        internal HisServiceDefaultPatyDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SERVICE_DEFAULT_PATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceDefaultPatyCheck checker = new HisServiceDefaultPatyCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_DEFAULT_PATY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisServiceDefaultPatyDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SERVICE_DEFAULT_PATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceDefaultPatyCheck checker = new HisServiceDefaultPatyCheck(param);
                List<HIS_SERVICE_DEFAULT_PATY> listRaw = new List<HIS_SERVICE_DEFAULT_PATY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisServiceDefaultPatyDAO.DeleteList(listData);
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
