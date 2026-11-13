using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiet
{
    partial class HisDietGet : BusinessBase
    {
        internal HIS_DIET GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisDietFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DIET GetByCode(string code, HisDietFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDietDAO.GetByCode(code, filter.Query());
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
