using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBltyPreparations
{
    partial class HisBltyPreparationsGet : BusinessBase
    {
        internal V_HIS_BLTY_PREPARATIONS GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisBltyPreparationsViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_BLTY_PREPARATIONS GetViewByCode(string code, HisBltyPreparationsViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBltyPreparationsDAO.GetViewByCode(code, filter.Query());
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
