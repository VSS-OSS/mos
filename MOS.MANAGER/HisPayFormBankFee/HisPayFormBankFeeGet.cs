using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPayFormBankFee
{
    partial class HisPayFormBankFeeGet : BusinessBase
    {
        internal HisPayFormBankFeeGet()
            : base()
        {

        }

        internal HisPayFormBankFeeGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PAY_FORM_BANK_FEE> Get(HisPayFormBankFeeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPayFormBankFeeDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PAY_FORM_BANK_FEE GetById(long id)
        {
            try
            {
                return GetById(id, new HisPayFormBankFeeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PAY_FORM_BANK_FEE GetById(long id, HisPayFormBankFeeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPayFormBankFeeDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
