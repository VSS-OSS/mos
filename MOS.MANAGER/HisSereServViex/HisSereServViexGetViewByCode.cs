using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServViex
{
    partial class HisSereServViexGet : BusinessBase
    {
        internal V_HIS_SERE_SERV_VIEX GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSereServViexViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SERE_SERV_VIEX GetViewByCode(string code, HisSereServViexViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServViexDAO.GetViewByCode(code, filter.Query());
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
