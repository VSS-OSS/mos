using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatGet : BusinessBase
    {
        internal V_HIS_TUBERCULOSIS_TREAT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisTuberculosisTreatViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TUBERCULOSIS_TREAT GetViewByCode(string code, HisTuberculosisTreatViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTuberculosisTreatDAO.GetViewByCode(code, filter.Query());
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
