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
        internal HIS_MACHINE_INSPECTION GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisMachineInspectionFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MACHINE_INSPECTION GetByCode(string code, HisMachineInspectionFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMachineInspectionDAO.GetByCode(code, filter.Query());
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
