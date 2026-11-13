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
        internal V_HIS_TREATMENT_EXT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisTreatmentExtViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TREATMENT_EXT GetViewByCode(string code, HisTreatmentExtViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentExtDAO.GetViewByCode(code, filter.Query());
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
