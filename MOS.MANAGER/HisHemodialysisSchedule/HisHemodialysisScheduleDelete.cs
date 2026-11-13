using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleDelete : BusinessBase
    {
        internal HisHemodialysisScheduleDelete()
            : base()
        {

        }

        internal HisHemodialysisScheduleDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHemodialysisScheduleCheck checker = new HisHemodialysisScheduleCheck(param);
                valid = valid && IsNotNull(data);
                HIS_HEMODIALYSIS_SCHEDULE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisHemodialysisScheduleDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHemodialysisScheduleCheck checker = new HisHemodialysisScheduleCheck(param);
                List<HIS_HEMODIALYSIS_SCHEDULE> listRaw = new List<HIS_HEMODIALYSIS_SCHEDULE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisHemodialysisScheduleDAO.DeleteList(listData);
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
