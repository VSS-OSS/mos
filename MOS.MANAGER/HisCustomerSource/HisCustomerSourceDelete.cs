using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisCustomerSource
{
    partial class HisCustomerSourceDelete : BusinessBase
    {
        internal HisCustomerSourceDelete()
            : base()
        {

        }

        internal HisCustomerSourceDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_CUSTOMER_SOURCE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCustomerSourceCheck checker = new HisCustomerSourceCheck(param);
                valid = valid && IsNotNull(data);
                HIS_CUSTOMER_SOURCE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisCustomerSourceDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_CUSTOMER_SOURCE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCustomerSourceCheck checker = new HisCustomerSourceCheck(param);
                List<HIS_CUSTOMER_SOURCE> listRaw = new List<HIS_CUSTOMER_SOURCE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisCustomerSourceDAO.DeleteList(listData);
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
