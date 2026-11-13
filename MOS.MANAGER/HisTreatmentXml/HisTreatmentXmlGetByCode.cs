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
        internal HIS_TREATMENT_XML GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisTreatmentXmlFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_XML GetByCode(string code, HisTreatmentXmlFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlDAO.GetByCode(code, filter.Query());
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
