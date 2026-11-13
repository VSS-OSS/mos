using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisReceivingReport
{
    partial class HisReceivingReportDelete : BusinessBase
    {
        internal HisReceivingReportDelete()
            : base()
        {

        }

        internal HisReceivingReportDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_RECEIVING_REPORT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisReceivingReportCheck checker = new HisReceivingReportCheck(param);
                valid = valid && IsNotNull(data);
                HIS_RECEIVING_REPORT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisReceivingReportDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_RECEIVING_REPORT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisReceivingReportCheck checker = new HisReceivingReportCheck(param);
                List<HIS_RECEIVING_REPORT> listRaw = new List<HIS_RECEIVING_REPORT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisReceivingReportDAO.DeleteList(listData);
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
