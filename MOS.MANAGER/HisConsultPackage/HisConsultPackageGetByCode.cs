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
        internal HIS_CONSULT_PACKAGE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisConsultPackageFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULT_PACKAGE GetByCode(string code, HisConsultPackageFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultPackageDAO.GetByCode(code, filter.Query());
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
