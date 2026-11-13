using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProfile
{
    partial class HisKskProfileGet : BusinessBase
    {
        internal V_HIS_KSK_PROFILE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisKskProfileViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_KSK_PROFILE GetViewByCode(string code, HisKskProfileViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProfileDAO.GetViewByCode(code, filter.Query());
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
