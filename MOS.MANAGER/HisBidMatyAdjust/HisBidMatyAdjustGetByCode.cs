using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustGet : BusinessBase
    {
        internal HIS_BID_MATY_ADJUST GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisBidMatyAdjustFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_MATY_ADJUST GetByCode(string code, HisBidMatyAdjustFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMatyAdjustDAO.GetByCode(code, filter.Query());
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
