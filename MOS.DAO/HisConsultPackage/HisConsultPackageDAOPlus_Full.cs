using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultPackage
{
    public partial class HisConsultPackageDAO : EntityBase
    {
        public List<V_HIS_CONSULT_PACKAGE> GetView(HisConsultPackageSO search, CommonParam param)
        {
            List<V_HIS_CONSULT_PACKAGE> result = new List<V_HIS_CONSULT_PACKAGE>();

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

        public HIS_CONSULT_PACKAGE GetByCode(string code, HisConsultPackageSO search)
        {
            HIS_CONSULT_PACKAGE result = null;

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
        
        public V_HIS_CONSULT_PACKAGE GetViewById(long id, HisConsultPackageSO search)
        {
            V_HIS_CONSULT_PACKAGE result = null;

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

        public V_HIS_CONSULT_PACKAGE GetViewByCode(string code, HisConsultPackageSO search)
        {
            V_HIS_CONSULT_PACKAGE result = null;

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

        public Dictionary<string, HIS_CONSULT_PACKAGE> GetDicByCode(HisConsultPackageSO search, CommonParam param)
        {
            Dictionary<string, HIS_CONSULT_PACKAGE> result = new Dictionary<string, HIS_CONSULT_PACKAGE>();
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
