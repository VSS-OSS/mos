using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServViex
{
    public partial class HisSereServViexDAO : EntityBase
    {
        private HisSereServViexCreate CreateWorker
        {
            get
            {
                return (HisSereServViexCreate)Worker.Get<HisSereServViexCreate>();
            }
        }
        private HisSereServViexUpdate UpdateWorker
        {
            get
            {
                return (HisSereServViexUpdate)Worker.Get<HisSereServViexUpdate>();
            }
        }
        private HisSereServViexDelete DeleteWorker
        {
            get
            {
                return (HisSereServViexDelete)Worker.Get<HisSereServViexDelete>();
            }
        }
        private HisSereServViexTruncate TruncateWorker
        {
            get
            {
                return (HisSereServViexTruncate)Worker.Get<HisSereServViexTruncate>();
            }
        }
        private HisSereServViexGet GetWorker
        {
            get
            {
                return (HisSereServViexGet)Worker.Get<HisSereServViexGet>();
            }
        }
        private HisSereServViexCheck CheckWorker
        {
            get
            {
                return (HisSereServViexCheck)Worker.Get<HisSereServViexCheck>();
            }
        }

        public bool Create(HIS_SERE_SERV_VIEX data)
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

        public bool CreateList(List<HIS_SERE_SERV_VIEX> listData)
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

        public bool Update(HIS_SERE_SERV_VIEX data)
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

        public bool UpdateList(List<HIS_SERE_SERV_VIEX> listData)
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

        public bool Delete(HIS_SERE_SERV_VIEX data)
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

        public bool DeleteList(List<HIS_SERE_SERV_VIEX> listData)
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

        public bool Truncate(HIS_SERE_SERV_VIEX data)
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

        public bool TruncateList(List<HIS_SERE_SERV_VIEX> listData)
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

        public List<HIS_SERE_SERV_VIEX> Get(HisSereServViexSO search, CommonParam param)
        {
            List<HIS_SERE_SERV_VIEX> result = new List<HIS_SERE_SERV_VIEX>();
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

        public HIS_SERE_SERV_VIEX GetById(long id, HisSereServViexSO search)
        {
            HIS_SERE_SERV_VIEX result = null;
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
