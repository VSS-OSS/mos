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
        internal HIS_LOCATION_NODE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisLocationNodeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_LOCATION_NODE GetByCode(string code, HisLocationNodeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisLocationNodeDAO.GetByCode(code, filter.Query());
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
