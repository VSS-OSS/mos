using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereNmse
{
    partial class HisSereNmseGet : BusinessBase
    {
        internal HIS_SERE_NMSE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSereNmseFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_NMSE GetByCode(string code, HisSereNmseFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereNmseDAO.GetByCode(code, filter.Query());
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
