using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseGet : BusinessBase
    {
        internal List<V_HIS_ECDS_DISEASE_CASE> GetView(HisEcdsDiseaseCaseViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisEcdsDiseaseCaseDAO.GetView(filter.Query(), param);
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
