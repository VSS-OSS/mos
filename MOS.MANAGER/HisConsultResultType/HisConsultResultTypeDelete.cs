using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisConsultResultType
{
    partial class HisConsultResultTypeDelete : BusinessBase
    {
        internal HisConsultResultTypeDelete()
            : base()
        {

        }

        internal HisConsultResultTypeDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_CONSULT_RESULT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultResultTypeCheck checker = new HisConsultResultTypeCheck(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULT_RESULT_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisConsultResultTypeDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_CONSULT_RESULT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultResultTypeCheck checker = new HisConsultResultTypeCheck(param);
                List<HIS_CONSULT_RESULT_TYPE> listRaw = new List<HIS_CONSULT_RESULT_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisConsultResultTypeDAO.DeleteList(listData);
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
