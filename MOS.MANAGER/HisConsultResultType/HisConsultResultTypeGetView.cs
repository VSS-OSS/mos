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
        internal List<V_HIS_CONSULT_RESULT_TYPE> GetView(HisConsultResultTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultResultTypeDAO.GetView(filter.Query(), param);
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
