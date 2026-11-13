using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyGet : BusinessBase
    {
        internal List<V_HIS_ANCILLARY_SERV_PATY> GetView(HisAncillaryServPatyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAncillaryServPatyDAO.GetView(filter.Query(), param);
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
