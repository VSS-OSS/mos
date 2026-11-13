using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAtcGroup
{
    partial class HisAtcGroupGet : BusinessBase
    {
        internal V_HIS_ATC_GROUP GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisAtcGroupViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_ATC_GROUP GetViewByCode(string code, HisAtcGroupViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAtcGroupDAO.GetViewByCode(code, filter.Query());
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
