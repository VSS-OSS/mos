using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXml
{
    partial class HisTreatmentXmlGet : BusinessBase
    {
        internal List<V_HIS_TREATMENT_XML> GetView(HisTreatmentXmlViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlDAO.GetView(filter.Query(), param);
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
