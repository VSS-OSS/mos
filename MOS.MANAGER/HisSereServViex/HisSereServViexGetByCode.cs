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
        internal HIS_SERE_SERV_VIEX GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSereServViexFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_SERV_VIEX GetByCode(string code, HisSereServViexFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServViexDAO.GetByCode(code, filter.Query());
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
