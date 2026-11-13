using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDiet
{
    partial class HisDietDelete : BusinessBase
    {
        internal HisDietDelete()
            : base()
        {

        }

        internal HisDietDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        /// <summary>
        /// Xoa mem theo id (set IS_DELETE = 1)
        /// </summary>
        internal bool Delete(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDietCheck checker = new HisDietCheck(param);
                HIS_DIET raw = null;
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisDietDAO.Delete(raw);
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

        internal bool Delete(HIS_DIET data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDietCheck checker = new HisDietCheck(param);
                valid = valid && IsNotNull(data);
                HIS_DIET raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisDietDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_DIET> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDietCheck checker = new HisDietCheck(param);
                List<HIS_DIET> listRaw = new List<HIS_DIET>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisDietDAO.DeleteList(listData);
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
