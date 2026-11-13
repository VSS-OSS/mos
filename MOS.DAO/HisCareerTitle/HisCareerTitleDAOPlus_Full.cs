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

        public HIS_CAREER_TITLE GetByCode(string code, HisCareerTitleSO search)
        {
            HIS_CAREER_TITLE result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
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

        public V_HIS_CAREER_TITLE GetViewByCode(string code, HisCareerTitleSO search)
        {
            V_HIS_CAREER_TITLE result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public Dictionary<string, HIS_CAREER_TITLE> GetDicByCode(HisCareerTitleSO search, CommonParam param)
        {
            Dictionary<string, HIS_CAREER_TITLE> result = new Dictionary<string, HIS_CAREER_TITLE>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {
            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
