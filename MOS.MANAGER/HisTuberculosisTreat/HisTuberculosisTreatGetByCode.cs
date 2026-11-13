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
        internal HIS_TUBERCULOSIS_TREAT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisTuberculosisTreatFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TUBERCULOSIS_TREAT GetByCode(string code, HisTuberculosisTreatFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTuberculosisTreatDAO.GetByCode(code, filter.Query());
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
