using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustGet : BusinessBase
    {
        internal V_HIS_BID_METY_ADJUST GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisBidMetyAdjustViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_BID_METY_ADJUST GetViewByCode(string code, HisBidMetyAdjustViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMetyAdjustDAO.GetViewByCode(code, filter.Query());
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
