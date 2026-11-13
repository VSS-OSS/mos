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
        internal List<V_HIS_SERE_SERV_VIEX> GetView(HisSereServViexViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServViexDAO.GetView(filter.Query(), param);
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
