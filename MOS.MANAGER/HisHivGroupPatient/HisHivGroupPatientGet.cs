using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHivGroupPatient
{
    partial class HisHivGroupPatientGet : BusinessBase
    {
        internal HisHivGroupPatientGet()
            : base()
        {

        }

        internal HisHivGroupPatientGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_HIV_GROUP_PATIENT> Get(HisHivGroupPatientFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHivGroupPatientDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HIV_GROUP_PATIENT GetById(long id)
        {
            try
            {
                return GetById(id, new HisHivGroupPatientFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HIV_GROUP_PATIENT GetById(long id, HisHivGroupPatientFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHivGroupPatientDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HIV_GROUP_PATIENT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisHivGroupPatientFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HIV_GROUP_PATIENT GetByCode(string code, HisHivGroupPatientFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHivGroupPatientDAO.GetByCode(code, filter.Query());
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
