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
        internal HIS_KSK_PROFILE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisKskProfileFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_PROFILE GetByCode(string code, HisKskProfileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProfileDAO.GetByCode(code, filter.Query());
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
