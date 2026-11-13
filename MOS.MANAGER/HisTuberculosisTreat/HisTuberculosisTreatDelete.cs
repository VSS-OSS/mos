using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatDelete : BusinessBase
    {
        internal HisTuberculosisTreatDelete()
            : base()
        {

        }

        internal HisTuberculosisTreatDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_TUBERCULOSIS_TREAT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTuberculosisTreatCheck checker = new HisTuberculosisTreatCheck(param);
                valid = valid && IsNotNull(data);
                HIS_TUBERCULOSIS_TREAT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisTuberculosisTreatDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_TUBERCULOSIS_TREAT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTuberculosisTreatCheck checker = new HisTuberculosisTreatCheck(param);
                List<HIS_TUBERCULOSIS_TREAT> listRaw = new List<HIS_TUBERCULOSIS_TREAT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisTuberculosisTreatDAO.DeleteList(listData);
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
