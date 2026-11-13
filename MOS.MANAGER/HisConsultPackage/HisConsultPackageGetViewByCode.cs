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
        internal V_HIS_CONSULT_PACKAGE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisConsultPackageViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CONSULT_PACKAGE GetViewByCode(string code, HisConsultPackageViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultPackageDAO.GetViewByCode(code, filter.Query());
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
