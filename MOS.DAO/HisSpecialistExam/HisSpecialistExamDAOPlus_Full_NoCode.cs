using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSpecialistExam
{
    public partial class HisSpecialistExamDAO : EntityBase
    {
        public List<V_HIS_SPECIALIST_EXAM> GetView(HisSpecialistExamSO search, CommonParam param)
        {
            List<V_HIS_SPECIALIST_EXAM> result = new List<V_HIS_SPECIALIST_EXAM>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public V_HIS_SPECIALIST_EXAM GetViewById(long id, HisSpecialistExamSO search)
        {
            V_HIS_SPECIALIST_EXAM result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
    }
}
