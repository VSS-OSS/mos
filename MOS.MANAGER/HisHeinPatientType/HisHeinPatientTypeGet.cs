using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHeinPatientType
{
    partial class HisHeinPatientTypeGet : BusinessBase
    {
        internal HisHeinPatientTypeGet()
            : base()
        {

        }

        internal HisHeinPatientTypeGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_HEIN_PATIENT_TYPE> Get(HisHeinPatientTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHeinPatientTypeDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HEIN_PATIENT_TYPE GetById(long id)
        {
            try
            {
                return GetById(id, new HisHeinPatientTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HEIN_PATIENT_TYPE GetById(long id, HisHeinPatientTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHeinPatientTypeDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
        internal HIS_HEIN_PATIENT_TYPE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisHeinPatientTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HEIN_PATIENT_TYPE GetByCode(string code, HisHeinPatientTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHeinPatientTypeDAO.GetByCode(code, filter.Query());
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
