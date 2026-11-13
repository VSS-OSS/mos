using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisCareerTitle
{
    public partial class HisCareerTitleDAO : EntityBase
    {
        public List<V_HIS_CAREER_TITLE> GetView(HisCareerTitleSO search, CommonParam param)
        {
            List<V_HIS_CAREER_TITLE> result = new List<V_HIS_CAREER_TITLE>();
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

        public V_HIS_CAREER_TITLE GetViewById(long id, HisCareerTitleSO search)
        {
            V_HIS_CAREER_TITLE result = null;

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
