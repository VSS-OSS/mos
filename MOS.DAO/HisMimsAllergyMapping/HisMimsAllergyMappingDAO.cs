using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsAllergyMapping
{
    public partial class HisMimsAllergyMappingDAO : EntityBase
    {
        private HisMimsAllergyMappingCreate CreateWorker
        {
            get
            {
                return (HisMimsAllergyMappingCreate)Worker.Get<HisMimsAllergyMappingCreate>();
            }
        }
        private HisMimsAllergyMappingUpdate UpdateWorker
        {
            get
            {
                return (HisMimsAllergyMappingUpdate)Worker.Get<HisMimsAllergyMappingUpdate>();
            }
        }
        private HisMimsAllergyMappingDelete DeleteWorker
        {
            get
            {
                return (HisMimsAllergyMappingDelete)Worker.Get<HisMimsAllergyMappingDelete>();
            }
        }
        private HisMimsAllergyMappingTruncate TruncateWorker
        {
            get
            {
                return (HisMimsAllergyMappingTruncate)Worker.Get<HisMimsAllergyMappingTruncate>();
            }
        }
        private HisMimsAllergyMappingGet GetWorker
        {
            get
            {
                return (HisMimsAllergyMappingGet)Worker.Get<HisMimsAllergyMappingGet>();
            }
        }
        private HisMimsAllergyMappingCheck CheckWorker
        {
            get
            {
                return (HisMimsAllergyMappingCheck)Worker.Get<HisMimsAllergyMappingCheck>();
            }
        }

        public bool Create(HIS_MIMS_ALLERGY_MAPPING data)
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

        public bool CreateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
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

        public bool Update(HIS_MIMS_ALLERGY_MAPPING data)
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

        public bool UpdateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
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

        public bool Delete(HIS_MIMS_ALLERGY_MAPPING data)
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

        public bool DeleteList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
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

        public bool Truncate(HIS_MIMS_ALLERGY_MAPPING data)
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

        public bool TruncateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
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

        public List<HIS_MIMS_ALLERGY_MAPPING> Get(HisMimsAllergyMappingSO search, CommonParam param)
        {
            List<HIS_MIMS_ALLERGY_MAPPING> result = new List<HIS_MIMS_ALLERGY_MAPPING>();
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

        public HIS_MIMS_ALLERGY_MAPPING GetById(long id, HisMimsAllergyMappingSO search)
        {
            HIS_MIMS_ALLERGY_MAPPING result = null;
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
