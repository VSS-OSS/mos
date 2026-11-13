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
        internal V_HIS_BANK_OAUTH GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisBankOauthViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_BANK_OAUTH GetViewByCode(string code, HisBankOauthViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBankOauthDAO.GetViewByCode(code, filter.Query());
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
