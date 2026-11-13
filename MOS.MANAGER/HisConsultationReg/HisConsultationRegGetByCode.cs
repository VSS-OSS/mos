using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultationReg
{
    partial class HisConsultationRegGet : BusinessBase
    {
        internal HIS_CONSULTATION_REG GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisConsultationRegFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULTATION_REG GetByCode(string code, HisConsultationRegFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultationRegDAO.GetByCode(code, filter.Query());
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
