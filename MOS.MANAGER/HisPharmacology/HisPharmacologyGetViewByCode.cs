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
        internal V_HIS_PHARMACOLOGY GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisPharmacologyViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PHARMACOLOGY GetViewByCode(string code, HisPharmacologyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPharmacologyDAO.GetViewByCode(code, filter.Query());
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
