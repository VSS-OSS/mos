using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedDelete : BusinessBase
    {
        internal HisExpMedimateUsedDelete()
            : base()
        {

        }

        internal HisExpMedimateUsedDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_EXP_MEDIMATE_USED data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisExpMedimateUsedCheck checker = new HisExpMedimateUsedCheck(param);
                valid = valid && IsNotNull(data);
                HIS_EXP_MEDIMATE_USED raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisExpMedimateUsedDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_EXP_MEDIMATE_USED> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisExpMedimateUsedCheck checker = new HisExpMedimateUsedCheck(param);
                List<HIS_EXP_MEDIMATE_USED> listRaw = new List<HIS_EXP_MEDIMATE_USED>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisExpMedimateUsedDAO.DeleteList(listData);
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
