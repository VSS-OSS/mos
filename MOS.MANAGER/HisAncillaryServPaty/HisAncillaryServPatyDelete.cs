using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyDelete : BusinessBase
    {
        internal HisAncillaryServPatyDelete()
            : base()
        {

        }

        internal HisAncillaryServPatyDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_ANCILLARY_SERV_PATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAncillaryServPatyCheck checker = new HisAncillaryServPatyCheck(param);
                valid = valid && IsNotNull(data);
                HIS_ANCILLARY_SERV_PATY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisAncillaryServPatyDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_ANCILLARY_SERV_PATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAncillaryServPatyCheck checker = new HisAncillaryServPatyCheck(param);
                List<HIS_ANCILLARY_SERV_PATY> listRaw = new List<HIS_ANCILLARY_SERV_PATY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisAncillaryServPatyDAO.DeleteList(listData);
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
