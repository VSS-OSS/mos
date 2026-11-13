using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseDelete : BusinessBase
    {
        internal HisEcdsDiseaseCaseDelete()
            : base()
        {

        }

        internal HisEcdsDiseaseCaseDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_ECDS_DISEASE_CASE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                valid = valid && IsNotNull(data);
                HIS_ECDS_DISEASE_CASE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisEcdsDiseaseCaseDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_ECDS_DISEASE_CASE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                List<HIS_ECDS_DISEASE_CASE> listRaw = new List<HIS_ECDS_DISEASE_CASE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisEcdsDiseaseCaseDAO.DeleteList(listData);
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
