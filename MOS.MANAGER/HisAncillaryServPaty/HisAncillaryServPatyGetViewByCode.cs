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
        internal V_HIS_ANCILLARY_SERV_PATY GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisAncillaryServPatyViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_ANCILLARY_SERV_PATY GetViewByCode(string code, HisAncillaryServPatyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAncillaryServPatyDAO.GetViewByCode(code, filter.Query());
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
