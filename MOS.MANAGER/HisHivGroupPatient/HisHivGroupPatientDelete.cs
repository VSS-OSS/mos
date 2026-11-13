using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHivGroupPatient
{
    partial class HisHivGroupPatientDelete : BusinessBase
    {
        internal HisHivGroupPatientDelete()
            : base()
        {

        }

        internal HisHivGroupPatientDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_HIV_GROUP_PATIENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHivGroupPatientCheck checker = new HisHivGroupPatientCheck(param);
                valid = valid && IsNotNull(data);
                HIS_HIV_GROUP_PATIENT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisHivGroupPatientDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_HIV_GROUP_PATIENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHivGroupPatientCheck checker = new HisHivGroupPatientCheck(param);
                List<HIS_HIV_GROUP_PATIENT> listRaw = new List<HIS_HIV_GROUP_PATIENT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisHivGroupPatientDAO.DeleteList(listData);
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
