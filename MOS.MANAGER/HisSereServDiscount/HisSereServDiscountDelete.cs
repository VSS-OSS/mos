using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServDiscount
{
    partial class HisSereServDiscountDelete : BusinessBase
    {
        internal HisSereServDiscountDelete()
            : base()
        {

        }

        internal HisSereServDiscountDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SERE_SERV_DISCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServDiscountCheck checker = new HisSereServDiscountCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SERE_SERV_DISCOUNT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSereServDiscountDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SERE_SERV_DISCOUNT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServDiscountCheck checker = new HisSereServDiscountCheck(param);
                List<HIS_SERE_SERV_DISCOUNT> listRaw = new List<HIS_SERE_SERV_DISCOUNT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSereServDiscountDAO.DeleteList(listData);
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
