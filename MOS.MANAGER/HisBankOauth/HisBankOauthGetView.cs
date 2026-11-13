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
        internal List<V_HIS_BANK_OAUTH> GetView(HisBankOauthViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBankOauthDAO.GetView(filter.Query(), param);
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
