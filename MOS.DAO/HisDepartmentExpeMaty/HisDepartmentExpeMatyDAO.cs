using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDepartmentExpeMaty
{
    public partial class HisDepartmentExpeMatyDAO : EntityBase
    {
        private HisDepartmentExpeMatyCreate CreateWorker
        {
            get
            {
                return (HisDepartmentExpeMatyCreate)Worker.Get<HisDepartmentExpeMatyCreate>();
            }
        }
        private HisDepartmentExpeMatyUpdate UpdateWorker
        {
            get
            {
                return (HisDepartmentExpeMatyUpdate)Worker.Get<HisDepartmentExpeMatyUpdate>();
            }
        }
        private HisDepartmentExpeMatyDelete DeleteWorker
        {
            get
            {
                return (HisDepartmentExpeMatyDelete)Worker.Get<HisDepartmentExpeMatyDelete>();
            }
        }
        private HisDepartmentExpeMatyTruncate TruncateWorker
        {
            get
            {
                return (HisDepartmentExpeMatyTruncate)Worker.Get<HisDepartmentExpeMatyTruncate>();
            }
        }
        private HisDepartmentExpeMatyGet GetWorker
        {
            get
            {
                return (HisDepartmentExpeMatyGet)Worker.Get<HisDepartmentExpeMatyGet>();
            }
        }
        private HisDepartmentExpeMatyCheck CheckWorker
        {
            get
            {
                return (HisDepartmentExpeMatyCheck)Worker.Get<HisDepartmentExpeMatyCheck>();
            }
        }

        public bool Create(HIS_DEPARTMENT_EXPE_MATY data)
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

        public bool CreateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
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

        public bool Update(HIS_DEPARTMENT_EXPE_MATY data)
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

        public bool UpdateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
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

        public bool Delete(HIS_DEPARTMENT_EXPE_MATY data)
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

        public bool DeleteList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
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

        public bool Truncate(HIS_DEPARTMENT_EXPE_MATY data)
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

        public bool TruncateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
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

        public List<HIS_DEPARTMENT_EXPE_MATY> Get(HisDepartmentExpeMatySO search, CommonParam param)
        {
            List<HIS_DEPARTMENT_EXPE_MATY> result = new List<HIS_DEPARTMENT_EXPE_MATY>();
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

        public HIS_DEPARTMENT_EXPE_MATY GetById(long id, HisDepartmentExpeMatySO search)
        {
            HIS_DEPARTMENT_EXPE_MATY result = null;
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
