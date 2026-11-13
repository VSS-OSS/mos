using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackage
{
    partial class HisPatientPackageGet : BusinessBase
    {
        internal HisPatientPackageGet()
            : base()
        {

        }

        internal HisPatientPackageGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PATIENT_PACKAGE> Get(HisPatientPackageFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_PACKAGE GetById(long id)
        {
            try
            {
                return GetById(id, new HisPatientPackageFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_PACKAGE GetById(long id, HisPatientPackageFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDAO.GetById(id, filter.Query());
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
