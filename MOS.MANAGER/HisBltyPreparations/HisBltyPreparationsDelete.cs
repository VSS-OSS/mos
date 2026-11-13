using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBltyPreparations
{
    partial class HisBltyPreparationsDelete : BusinessBase
    {
        internal HisBltyPreparationsDelete()
            : base()
        {

        }

        internal HisBltyPreparationsDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_BLTY_PREPARATIONS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBltyPreparationsCheck checker = new HisBltyPreparationsCheck(param);
                valid = valid && IsNotNull(data);
                HIS_BLTY_PREPARATIONS raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisBltyPreparationsDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_BLTY_PREPARATIONS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBltyPreparationsCheck checker = new HisBltyPreparationsCheck(param);
                List<HIS_BLTY_PREPARATIONS> listRaw = new List<HIS_BLTY_PREPARATIONS>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisBltyPreparationsDAO.DeleteList(listData);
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
