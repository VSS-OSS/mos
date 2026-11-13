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
        internal V_HIS_SERE_NMSE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSereNmseViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SERE_NMSE GetViewByCode(string code, HisSereNmseViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereNmseDAO.GetViewByCode(code, filter.Query());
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
