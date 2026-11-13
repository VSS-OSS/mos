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
        internal HIS_BID_METY_ADJUST GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisBidMetyAdjustFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_METY_ADJUST GetByCode(string code, HisBidMetyAdjustFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMetyAdjustDAO.GetByCode(code, filter.Query());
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
