using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisLocationNode
{
    partial class HisLocationNodeDelete : BusinessBase
    {
        internal HisLocationNodeDelete()
            : base()
        {

        }

        internal HisLocationNodeDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_LOCATION_NODE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisLocationNodeCheck checker = new HisLocationNodeCheck(param);
                valid = valid && IsNotNull(data);
                HIS_LOCATION_NODE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisLocationNodeDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_LOCATION_NODE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisLocationNodeCheck checker = new HisLocationNodeCheck(param);
                List<HIS_LOCATION_NODE> listRaw = new List<HIS_LOCATION_NODE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisLocationNodeDAO.DeleteList(listData);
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
