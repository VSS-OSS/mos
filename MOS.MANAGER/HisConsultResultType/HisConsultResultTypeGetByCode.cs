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
        internal HIS_CONSULT_RESULT_TYPE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisConsultResultTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULT_RESULT_TYPE GetByCode(string code, HisConsultResultTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultResultTypeDAO.GetByCode(code, filter.Query());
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
