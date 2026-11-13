using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultPackage
{
    partial class HisConsultPackageGet : BusinessBase
    {
        internal List<V_HIS_CONSULT_PACKAGE> GetView(HisConsultPackageViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultPackageDAO.GetView(filter.Query(), param);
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
