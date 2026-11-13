using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsMapping
{
    public partial class HisMimsMappingDAO : EntityBase
    {
        private HisMimsMappingCreate CreateWorker
        {
            get
            {
                return (HisMimsMappingCreate)Worker.Get<HisMimsMappingCreate>();
            }
        }
        private HisMimsMappingUpdate UpdateWorker
        {
            get
            {
                return (HisMimsMappingUpdate)Worker.Get<HisMimsMappingUpdate>();
            }
        }
        private HisMimsMappingDelete DeleteWorker
        {
            get
            {
                return (HisMimsMappingDelete)Worker.Get<HisMimsMappingDelete>();
            }
        }
        private HisMimsMappingTruncate TruncateWorker
        {
            get
            {
                return (HisMimsMappingTruncate)Worker.Get<HisMimsMappingTruncate>();
            }
        }
        private HisMimsMappingGet GetWorker
        {
            get
            {
                return (HisMimsMappingGet)Worker.Get<HisMimsMappingGet>();
            }
        }
        private HisMimsMappingCheck CheckWorker
        {
            get
            {
                return (HisMimsMappingCheck)Worker.Get<HisMimsMappingCheck>();
            }
        }

        public bool Create(HIS_MIMS_MAPPING data)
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

        public bool CreateList(List<HIS_MIMS_MAPPING> listData)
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

        public bool Update(HIS_MIMS_MAPPING data)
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

        public bool UpdateList(List<HIS_MIMS_MAPPING> listData)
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

        public bool Delete(HIS_MIMS_MAPPING data)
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

        public bool DeleteList(List<HIS_MIMS_MAPPING> listData)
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

        public bool Truncate(HIS_MIMS_MAPPING data)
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

        public bool TruncateList(List<HIS_MIMS_MAPPING> listData)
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

        public List<HIS_MIMS_MAPPING> Get(HisMimsMappingSO search, CommonParam param)
        {
            List<HIS_MIMS_MAPPING> result = new List<HIS_MIMS_MAPPING>();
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

        public HIS_MIMS_MAPPING GetById(long id, HisMimsMappingSO search)
        {
            HIS_MIMS_MAPPING result = null;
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
