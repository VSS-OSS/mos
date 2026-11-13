using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMachineInspection
{
    partial class HisMachineInspectionDelete : BusinessBase
    {
        internal HisMachineInspectionDelete()
            : base()
        {

        }

        internal HisMachineInspectionDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_MACHINE_INSPECTION data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMachineInspectionCheck checker = new HisMachineInspectionCheck(param);
                valid = valid && IsNotNull(data);
                HIS_MACHINE_INSPECTION raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisMachineInspectionDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_MACHINE_INSPECTION> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMachineInspectionCheck checker = new HisMachineInspectionCheck(param);
                List<HIS_MACHINE_INSPECTION> listRaw = new List<HIS_MACHINE_INSPECTION>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisMachineInspectionDAO.DeleteList(listData);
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
