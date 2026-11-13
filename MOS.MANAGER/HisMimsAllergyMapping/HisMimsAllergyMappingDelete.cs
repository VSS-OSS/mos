using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingDelete : BusinessBase
    {
        internal HisMimsAllergyMappingDelete()
            : base()
        {

        }

        internal HisMimsAllergyMappingDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_MIMS_ALLERGY_MAPPING data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsAllergyMappingCheck checker = new HisMimsAllergyMappingCheck(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_ALLERGY_MAPPING raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisMimsAllergyMappingDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsAllergyMappingCheck checker = new HisMimsAllergyMappingCheck(param);
                List<HIS_MIMS_ALLERGY_MAPPING> listRaw = new List<HIS_MIMS_ALLERGY_MAPPING>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisMimsAllergyMappingDAO.DeleteList(listData);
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
