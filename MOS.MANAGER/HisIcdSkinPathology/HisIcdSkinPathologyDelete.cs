using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyDelete : BusinessBase
    {
        internal HisIcdSkinPathologyDelete()
            : base()
        {

        }

        internal HisIcdSkinPathologyDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_ICD_SKIN_PATHOLOGY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisIcdSkinPathologyCheck checker = new HisIcdSkinPathologyCheck(param);
                valid = valid && IsNotNull(data);
                HIS_ICD_SKIN_PATHOLOGY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisIcdSkinPathologyDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisIcdSkinPathologyCheck checker = new HisIcdSkinPathologyCheck(param);
                List<HIS_ICD_SKIN_PATHOLOGY> listRaw = new List<HIS_ICD_SKIN_PATHOLOGY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisIcdSkinPathologyDAO.DeleteList(listData);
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
