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
        internal List<V_HIS_MACHINE_INSPECTION> GetView(HisMachineInspectionViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMachineInspectionDAO.GetView(filter.Query(), param);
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
