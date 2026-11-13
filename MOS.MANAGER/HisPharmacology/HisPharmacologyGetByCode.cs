using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPharmacology
{
    partial class HisPharmacologyGet : BusinessBase
    {
        internal HIS_PHARMACOLOGY GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPharmacologyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PHARMACOLOGY GetByCode(string code, HisPharmacologyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPharmacologyDAO.GetByCode(code, filter.Query());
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
