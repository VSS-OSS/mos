using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProfile
{
    partial class HisKskProfileGet : BusinessBase
    {
        internal List<V_HIS_KSK_PROFILE> GetView(HisKskProfileViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProfileDAO.GetView(filter.Query(), param);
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
