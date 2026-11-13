using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPayFormBankFee
{
    partial class HisPayFormBankFeeDelete : BusinessBase
    {
        internal HisPayFormBankFeeDelete()
            : base()
        {

        }

        internal HisPayFormBankFeeDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_PAY_FORM_BANK_FEE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPayFormBankFeeCheck checker = new HisPayFormBankFeeCheck(param);
                valid = valid && IsNotNull(data);
                HIS_PAY_FORM_BANK_FEE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisPayFormBankFeeDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_PAY_FORM_BANK_FEE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPayFormBankFeeCheck checker = new HisPayFormBankFeeCheck(param);
                List<HIS_PAY_FORM_BANK_FEE> listRaw = new List<HIS_PAY_FORM_BANK_FEE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisPayFormBankFeeDAO.DeleteList(listData);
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
