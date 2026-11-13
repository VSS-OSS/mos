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
        internal HIS_ANCILLARY_SERV_PATY GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisAncillaryServPatyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ANCILLARY_SERV_PATY GetByCode(string code, HisAncillaryServPatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAncillaryServPatyDAO.GetByCode(code, filter.Query());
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
