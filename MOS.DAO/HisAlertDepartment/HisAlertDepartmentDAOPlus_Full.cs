using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisAlertDepartment
{
    public partial class HisAlertDepartmentDAO : EntityBase
    {
        public List<V_HIS_ALERT_DEPARTMENT> GetView(HisAlertDepartmentSO search, CommonParam param)
        {
            List<V_HIS_ALERT_DEPARTMENT> result = new List<V_HIS_ALERT_DEPARTMENT>();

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

        public HIS_ALERT_DEPARTMENT GetByCode(string code, HisAlertDepartmentSO search)
        {
            HIS_ALERT_DEPARTMENT result = null;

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
        
        public V_HIS_ALERT_DEPARTMENT GetViewById(long id, HisAlertDepartmentSO search)
        {
            V_HIS_ALERT_DEPARTMENT result = null;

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

        public V_HIS_ALERT_DEPARTMENT GetViewByCode(string code, HisAlertDepartmentSO search)
        {
            V_HIS_ALERT_DEPARTMENT result = null;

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

        public Dictionary<string, HIS_ALERT_DEPARTMENT> GetDicByCode(HisAlertDepartmentSO search, CommonParam param)
        {
            Dictionary<string, HIS_ALERT_DEPARTMENT> result = new Dictionary<string, HIS_ALERT_DEPARTMENT>();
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
