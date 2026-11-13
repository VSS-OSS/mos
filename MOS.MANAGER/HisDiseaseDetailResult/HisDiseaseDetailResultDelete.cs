using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultDelete : BusinessBase
    {
        internal HisDiseaseDetailResultDelete()
            : base()
        {

        }

        internal HisDiseaseDetailResultDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_DISEASE_DETAIL_RESULT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDiseaseDetailResultCheck checker = new HisDiseaseDetailResultCheck(param);
                valid = valid && IsNotNull(data);
                HIS_DISEASE_DETAIL_RESULT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisDiseaseDetailResultDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_DISEASE_DETAIL_RESULT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDiseaseDetailResultCheck checker = new HisDiseaseDetailResultCheck(param);
                List<HIS_DISEASE_DETAIL_RESULT> listRaw = new List<HIS_DISEASE_DETAIL_RESULT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisDiseaseDetailResultDAO.DeleteList(listData);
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
