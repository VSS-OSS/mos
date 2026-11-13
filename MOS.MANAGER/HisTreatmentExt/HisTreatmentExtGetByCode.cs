using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentExt
{
    partial class HisTreatmentExtGet : BusinessBase
    {
        internal HIS_TREATMENT_EXT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisTreatmentExtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_EXT GetByCode(string code, HisTreatmentExtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentExtDAO.GetByCode(code, filter.Query());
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
