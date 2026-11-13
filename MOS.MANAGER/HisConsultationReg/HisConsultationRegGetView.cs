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
        internal List<V_HIS_CONSULTATION_REG> GetView(HisConsultationRegViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultationRegDAO.GetView(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
        internal V_HIS_CONSULTATION_REG GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisConsultationRegViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CONSULTATION_REG GetViewByCode(string code, HisConsultationRegViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultationRegDAO.GetViewByCode(code, filter.Query());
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
