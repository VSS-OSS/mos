using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBankOauth
{
    partial class HisBankOauthGet : BusinessBase
    {
        internal HIS_BANK_OAUTH GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisBankOauthFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BANK_OAUTH GetByCode(string code, HisBankOauthFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBankOauthDAO.GetByCode(code, filter.Query());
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
