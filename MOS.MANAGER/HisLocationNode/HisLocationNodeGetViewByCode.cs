using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisLocationNode
{
    partial class HisLocationNodeGet : BusinessBase
    {
        internal V_HIS_LOCATION_NODE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisLocationNodeViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_LOCATION_NODE GetViewByCode(string code, HisLocationNodeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisLocationNodeDAO.GetViewByCode(code, filter.Query());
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
