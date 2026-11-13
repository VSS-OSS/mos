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
        internal HIS_BLTY_PREPARATIONS GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisBltyPreparationsFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BLTY_PREPARATIONS GetByCode(string code, HisBltyPreparationsFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBltyPreparationsDAO.GetByCode(code, filter.Query());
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
