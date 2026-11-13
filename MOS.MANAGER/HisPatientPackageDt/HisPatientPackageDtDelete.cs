using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientPackageDt
{
    partial class HisPatientPackageDtDelete : BusinessBase
    {
        internal HisPatientPackageDtDelete()
            : base()
        {

        }

        internal HisPatientPackageDtDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_PATIENT_PACKAGE_DT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientPackageDtCheck checker = new HisPatientPackageDtCheck(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_PACKAGE_DT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisPatientPackageDtDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_PATIENT_PACKAGE_DT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientPackageDtCheck checker = new HisPatientPackageDtCheck(param);
                List<HIS_PATIENT_PACKAGE_DT> listRaw = new List<HIS_PATIENT_PACKAGE_DT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisPatientPackageDtDAO.DeleteList(listData);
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
