using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPreparationsBlood
{
    partial class HisPreparationsBloodDelete : BusinessBase
    {
        internal HisPreparationsBloodDelete()
            : base()
        {

        }

        internal HisPreparationsBloodDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_PREPARATIONS_BLOOD data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPreparationsBloodCheck checker = new HisPreparationsBloodCheck(param);
                valid = valid && IsNotNull(data);
                HIS_PREPARATIONS_BLOOD raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisPreparationsBloodDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_PREPARATIONS_BLOOD> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPreparationsBloodCheck checker = new HisPreparationsBloodCheck(param);
                List<HIS_PREPARATIONS_BLOOD> listRaw = new List<HIS_PREPARATIONS_BLOOD>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisPreparationsBloodDAO.DeleteList(listData);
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
