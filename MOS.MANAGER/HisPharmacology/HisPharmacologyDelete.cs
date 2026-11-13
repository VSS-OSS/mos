using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPharmacology
{
    partial class HisPharmacologyDelete : BusinessBase
    {
        internal HisPharmacologyDelete()
            : base()
        {

        }

        internal HisPharmacologyDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_PHARMACOLOGY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPharmacologyCheck checker = new HisPharmacologyCheck(param);
                valid = valid && IsNotNull(data);
                HIS_PHARMACOLOGY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisPharmacologyDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_PHARMACOLOGY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPharmacologyCheck checker = new HisPharmacologyCheck(param);
                List<HIS_PHARMACOLOGY> listRaw = new List<HIS_PHARMACOLOGY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisPharmacologyDAO.DeleteList(listData);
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
