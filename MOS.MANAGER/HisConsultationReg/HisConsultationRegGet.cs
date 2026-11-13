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
        internal HisConsultationRegGet()
            : base()
        {

        }

        internal HisConsultationRegGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CONSULTATION_REG> Get(HisConsultationRegFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultationRegDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULTATION_REG GetById(long id)
        {
            try
            {
                return GetById(id, new HisConsultationRegFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULTATION_REG GetById(long id, HisConsultationRegFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultationRegDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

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
