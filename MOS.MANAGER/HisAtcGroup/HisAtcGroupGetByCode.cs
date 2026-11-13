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
        internal HIS_ATC_GROUP GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisAtcGroupFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ATC_GROUP GetByCode(string code, HisAtcGroupFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAtcGroupDAO.GetByCode(code, filter.Query());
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
