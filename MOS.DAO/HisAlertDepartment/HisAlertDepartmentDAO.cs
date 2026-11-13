using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisAlertDepartment
{
    public partial class HisAlertDepartmentDAO : EntityBase
    {
        private HisAlertDepartmentCreate CreateWorker
        {
            get
            {
                return (HisAlertDepartmentCreate)Worker.Get<HisAlertDepartmentCreate>();
            }
        }
        private HisAlertDepartmentUpdate UpdateWorker
        {
            get
            {
                return (HisAlertDepartmentUpdate)Worker.Get<HisAlertDepartmentUpdate>();
            }
        }
        private HisAlertDepartmentDelete DeleteWorker
        {
            get
            {
                return (HisAlertDepartmentDelete)Worker.Get<HisAlertDepartmentDelete>();
            }
        }
        private HisAlertDepartmentTruncate TruncateWorker
        {
            get
            {
                return (HisAlertDepartmentTruncate)Worker.Get<HisAlertDepartmentTruncate>();
            }
        }
        private HisAlertDepartmentGet GetWorker
        {
            get
            {
                return (HisAlertDepartmentGet)Worker.Get<HisAlertDepartmentGet>();
            }
        }
        private HisAlertDepartmentCheck CheckWorker
        {
            get
            {
                return (HisAlertDepartmentCheck)Worker.Get<HisAlertDepartmentCheck>();
            }
        }

        public bool Create(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                result = CreateWorker.Create(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool CreateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;
            try
            {
                result = CreateWorker.CreateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Update(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.Update(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool UpdateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.UpdateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Delete(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                result = DeleteWorker.Delete(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool DeleteList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;

            try
            {
                result = DeleteWorker.DeleteList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Truncate(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.Truncate(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool TruncateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.TruncateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<HIS_ALERT_DEPARTMENT> Get(HisAlertDepartmentSO search, CommonParam param)
        {
            List<HIS_ALERT_DEPARTMENT> result = new List<HIS_ALERT_DEPARTMENT>();
            try
            {
                result = GetWorker.Get(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public HIS_ALERT_DEPARTMENT GetById(long id, HisAlertDepartmentSO search)
        {
            HIS_ALERT_DEPARTMENT result = null;
            try
            {
                result = GetWorker.GetById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public bool IsUnLock(long id)
        {
            try
            {
                return CheckWorker.IsUnLock(id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
