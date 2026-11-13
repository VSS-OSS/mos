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
        internal List<V_HIS_SERE_NMSE> GetView(HisSereNmseViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereNmseDAO.GetView(filter.Query(), param);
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
