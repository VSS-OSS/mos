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
        internal V_HIS_TREATMENT_XML GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisTreatmentXmlViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TREATMENT_XML GetViewByCode(string code, HisTreatmentXmlViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlDAO.GetViewByCode(code, filter.Query());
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
