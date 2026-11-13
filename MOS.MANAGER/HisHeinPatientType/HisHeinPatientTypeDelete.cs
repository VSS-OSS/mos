using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHeinPatientType
{
    partial class HisHeinPatientTypeDelete : BusinessBase
    {
        internal HisHeinPatientTypeDelete()
            : base()
        {

        }

        internal HisHeinPatientTypeDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_HEIN_PATIENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHeinPatientTypeCheck checker = new HisHeinPatientTypeCheck(param);
                valid = valid && IsNotNull(data);
                HIS_HEIN_PATIENT_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisHeinPatientTypeDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_HEIN_PATIENT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHeinPatientTypeCheck checker = new HisHeinPatientTypeCheck(param);
                List<HIS_HEIN_PATIENT_TYPE> listRaw = new List<HIS_HEIN_PATIENT_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisHeinPatientTypeDAO.DeleteList(listData);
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
