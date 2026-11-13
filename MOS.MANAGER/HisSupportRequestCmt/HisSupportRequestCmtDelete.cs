using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtDelete : BusinessBase
    {
        internal HisSupportRequestCmtDelete()
            : base()
        {

        }

        internal HisSupportRequestCmtDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SUPPORT_REQUEST_CMT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestCmtCheck checker = new HisSupportRequestCmtCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST_CMT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSupportRequestCmtDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SUPPORT_REQUEST_CMT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestCmtCheck checker = new HisSupportRequestCmtCheck(param);
                List<HIS_SUPPORT_REQUEST_CMT> listRaw = new List<HIS_SUPPORT_REQUEST_CMT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSupportRequestCmtDAO.DeleteList(listData);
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
