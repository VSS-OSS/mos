using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceTesa
{
    partial class HisServiceTesaGet : BusinessBase
    {
        internal V_HIS_SERVICE_TESA GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisServiceTesaViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SERVICE_TESA GetViewByCode(string code, HisServiceTesaViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceTesaDAO.GetViewByCode(code, filter.Query());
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
