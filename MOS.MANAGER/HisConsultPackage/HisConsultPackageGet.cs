using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultPackage
{
    partial class HisConsultPackageGet : BusinessBase
    {
        internal HisConsultPackageGet()
            : base()
        {

        }

        internal HisConsultPackageGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CONSULT_PACKAGE> Get(HisConsultPackageFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultPackageDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULT_PACKAGE GetById(long id)
        {
            try
            {
                return GetById(id, new HisConsultPackageFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULT_PACKAGE GetById(long id, HisConsultPackageFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultPackageDAO.GetById(id, filter.Query());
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
