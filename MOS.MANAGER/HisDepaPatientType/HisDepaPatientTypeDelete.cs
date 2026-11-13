using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDepaPatientType
{
    partial class HisDepaPatientTypeDelete : BusinessBase
    {
        internal HisDepaPatientTypeDelete()
            : base()
        {

        }

        internal HisDepaPatientTypeDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_DEPA_PATIENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDepaPatientTypeCheck checker = new HisDepaPatientTypeCheck(param);
                valid = valid && IsNotNull(data);
                HIS_DEPA_PATIENT_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisDepaPatientTypeDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_DEPA_PATIENT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDepaPatientTypeCheck checker = new HisDepaPatientTypeCheck(param);
                List<HIS_DEPA_PATIENT_TYPE> listRaw = new List<HIS_DEPA_PATIENT_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisDepaPatientTypeDAO.DeleteList(listData);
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
