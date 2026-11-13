using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisDelete : BusinessBase
    {
        internal HisRegimenTuberculosisDelete()
            : base()
        {

        }

        internal HisRegimenTuberculosisDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_REGIMEN_TUBERCULOSIS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisRegimenTuberculosisCheck checker = new HisRegimenTuberculosisCheck(param);
                valid = valid && IsNotNull(data);
                HIS_REGIMEN_TUBERCULOSIS raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisRegimenTuberculosisDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_REGIMEN_TUBERCULOSIS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisRegimenTuberculosisCheck checker = new HisRegimenTuberculosisCheck(param);
                List<HIS_REGIMEN_TUBERCULOSIS> listRaw = new List<HIS_REGIMEN_TUBERCULOSIS>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisRegimenTuberculosisDAO.DeleteList(listData);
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
