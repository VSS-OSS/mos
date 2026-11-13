using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentBedRoom
{
    partial class HisTreatmentBedRoomGet : BusinessBase
    {
        internal List<V_HIS_TREATMENT_BED_ROOM_2> GetView2(HisTreatmentBedRoomView2FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentBedRoomDAO.GetView2(filter.Query(), param);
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
