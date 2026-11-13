using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepaPatientType
{
    partial class HisDepaPatientTypeGet : BusinessBase
    {
        internal HisDepaPatientTypeGet()
            : base()
        {

        }

        internal HisDepaPatientTypeGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_DEPA_PATIENT_TYPE> Get(HisDepaPatientTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepaPatientTypeDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DEPA_PATIENT_TYPE GetById(long id)
        {
            try
            {
                return GetById(id, new HisDepaPatientTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DEPA_PATIENT_TYPE GetById(long id, HisDepaPatientTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepaPatientTypeDAO.GetById(id, filter.Query());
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
