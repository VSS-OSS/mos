using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceSpeciality
{
    partial class HisServiceSpecialityGet : BusinessBase
    {
        internal HisServiceSpecialityGet()
            : base()
        {

        }

        internal HisServiceSpecialityGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERVICE_SPECIALITY> Get(HisServiceSpecialityFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceSpecialityDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_SPECIALITY GetById(long id)
        {
            try
            {
                return GetById(id, new HisServiceSpecialityFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_SPECIALITY GetById(long id, HisServiceSpecialityFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceSpecialityDAO.GetById(id, filter.Query());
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
