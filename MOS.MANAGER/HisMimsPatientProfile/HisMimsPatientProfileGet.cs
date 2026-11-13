using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileGet : BusinessBase
    {
        internal HisMimsPatientProfileGet()
            : base()
        {

        }

        internal HisMimsPatientProfileGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_MIMS_PATIENT_PROFILE> Get(HisMimsPatientProfileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsPatientProfileDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_PATIENT_PROFILE GetById(long id)
        {
            try
            {
                return GetById(id, new HisMimsPatientProfileFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_PATIENT_PROFILE GetById(long id, HisMimsPatientProfileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsPatientProfileDAO.GetById(id, filter.Query());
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
