using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisConsultationReg
{
    partial class HisConsultationRegDelete : BusinessBase
    {
        internal HisConsultationRegDelete()
            : base()
        {

        }

        internal HisConsultationRegDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_CONSULTATION_REG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultationRegCheck checker = new HisConsultationRegCheck(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULTATION_REG raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisConsultationRegDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_CONSULTATION_REG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultationRegCheck checker = new HisConsultationRegCheck(param);
                List<HIS_CONSULTATION_REG> listRaw = new List<HIS_CONSULTATION_REG>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisConsultationRegDAO.DeleteList(listData);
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
