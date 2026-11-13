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
        internal HIS_SERVICE_TESA GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisServiceTesaFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_TESA GetByCode(string code, HisServiceTesaFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceTesaDAO.GetByCode(code, filter.Query());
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
