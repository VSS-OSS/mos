using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPreparationsBlood
{
    public partial class HisPreparationsBloodDAO : EntityBase
    {
        private HisPreparationsBloodCreate CreateWorker
        {
            get
            {
                return (HisPreparationsBloodCreate)Worker.Get<HisPreparationsBloodCreate>();
            }
        }
        private HisPreparationsBloodUpdate UpdateWorker
        {
            get
            {
                return (HisPreparationsBloodUpdate)Worker.Get<HisPreparationsBloodUpdate>();
            }
        }
        private HisPreparationsBloodDelete DeleteWorker
        {
            get
            {
                return (HisPreparationsBloodDelete)Worker.Get<HisPreparationsBloodDelete>();
            }
        }
        private HisPreparationsBloodTruncate TruncateWorker
        {
            get
            {
                return (HisPreparationsBloodTruncate)Worker.Get<HisPreparationsBloodTruncate>();
            }
        }
        private HisPreparationsBloodGet GetWorker
        {
            get
            {
                return (HisPreparationsBloodGet)Worker.Get<HisPreparationsBloodGet>();
            }
        }
        private HisPreparationsBloodCheck CheckWorker
        {
            get
            {
                return (HisPreparationsBloodCheck)Worker.Get<HisPreparationsBloodCheck>();
            }
        }

        public bool Create(HIS_PREPARATIONS_BLOOD data)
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

        public bool CreateList(List<HIS_PREPARATIONS_BLOOD> listData)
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

        public bool Update(HIS_PREPARATIONS_BLOOD data)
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

        public bool UpdateList(List<HIS_PREPARATIONS_BLOOD> listData)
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

        public bool Delete(HIS_PREPARATIONS_BLOOD data)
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

        public bool DeleteList(List<HIS_PREPARATIONS_BLOOD> listData)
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

        public bool Truncate(HIS_PREPARATIONS_BLOOD data)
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

        public bool TruncateList(List<HIS_PREPARATIONS_BLOOD> listData)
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

        public List<HIS_PREPARATIONS_BLOOD> Get(HisPreparationsBloodSO search, CommonParam param)
        {
            List<HIS_PREPARATIONS_BLOOD> result = new List<HIS_PREPARATIONS_BLOOD>();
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

        public HIS_PREPARATIONS_BLOOD GetById(long id, HisPreparationsBloodSO search)
        {
            HIS_PREPARATIONS_BLOOD result = null;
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
