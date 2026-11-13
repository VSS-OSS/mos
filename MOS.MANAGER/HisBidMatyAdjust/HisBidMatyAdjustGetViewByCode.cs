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
        internal V_HIS_BID_MATY_ADJUST GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisBidMatyAdjustViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_BID_MATY_ADJUST GetViewByCode(string code, HisBidMatyAdjustViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMatyAdjustDAO.GetViewByCode(code, filter.Query());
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
