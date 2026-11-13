using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentBedRoom
{
    public partial class HisTreatmentBedRoomDAO : EntityBase
    {
        public List<V_HIS_TREATMENT_BED_ROOM_2> GetView2(HisTreatmentBedRoomSO search, CommonParam param)
        {
            List<V_HIS_TREATMENT_BED_ROOM_2> result = new List<V_HIS_TREATMENT_BED_ROOM_2>();
            try
            {
                result = GetWorker.GetView2(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }
    }
}
