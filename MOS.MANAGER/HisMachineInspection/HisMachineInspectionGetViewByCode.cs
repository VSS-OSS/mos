using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMachineInspection
{
    partial class HisMachineInspectionGet : BusinessBase
    {
        internal V_HIS_MACHINE_INSPECTION GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisMachineInspectionViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_MACHINE_INSPECTION GetViewByCode(string code, HisMachineInspectionViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMachineInspectionDAO.GetViewByCode(code, filter.Query());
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
