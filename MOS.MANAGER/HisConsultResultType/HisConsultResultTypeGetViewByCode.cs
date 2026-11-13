using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultResultType
{
    partial class HisConsultResultTypeGet : BusinessBase
    {
        internal V_HIS_CONSULT_RESULT_TYPE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisConsultResultTypeViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CONSULT_RESULT_TYPE GetViewByCode(string code, HisConsultResultTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultResultTypeDAO.GetViewByCode(code, filter.Query());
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
