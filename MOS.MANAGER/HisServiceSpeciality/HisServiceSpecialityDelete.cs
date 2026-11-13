using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceSpeciality
{
    partial class HisServiceSpecialityDelete : BusinessBase
    {
        internal HisServiceSpecialityDelete()
            : base()
        {

        }

        internal HisServiceSpecialityDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SERVICE_SPECIALITY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceSpecialityCheck checker = new HisServiceSpecialityCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_SPECIALITY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisServiceSpecialityDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceSpecialityCheck checker = new HisServiceSpecialityCheck(param);
                List<HIS_SERVICE_SPECIALITY> listRaw = new List<HIS_SERVICE_SPECIALITY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisServiceSpecialityDAO.DeleteList(listData);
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
