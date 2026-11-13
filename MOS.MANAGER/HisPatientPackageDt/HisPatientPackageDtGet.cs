using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    partial class HisPatientPackageDtGet : BusinessBase
    {
        internal HisPatientPackageDtGet()
            : base()
        {

        }

        internal HisPatientPackageDtGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PATIENT_PACKAGE_DT> Get(HisPatientPackageDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDtDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_PACKAGE_DT GetById(long id)
        {
            try
            {
                return GetById(id, new HisPatientPackageDtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_PACKAGE_DT GetById(long id, HisPatientPackageDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDtDAO.GetById(id, filter.Query());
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
