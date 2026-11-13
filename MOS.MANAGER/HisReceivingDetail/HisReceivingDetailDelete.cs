using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisReceivingDetail
{
    partial class HisReceivingDetailDelete : BusinessBase
    {
        internal HisReceivingDetailDelete()
            : base()
        {

        }

        internal HisReceivingDetailDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_RECEIVING_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisReceivingDetailCheck checker = new HisReceivingDetailCheck(param);
                valid = valid && IsNotNull(data);
                HIS_RECEIVING_DETAIL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisReceivingDetailDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_RECEIVING_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisReceivingDetailCheck checker = new HisReceivingDetailCheck(param);
                List<HIS_RECEIVING_DETAIL> listRaw = new List<HIS_RECEIVING_DETAIL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisReceivingDetailDAO.DeleteList(listData);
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
