using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisIcdSkinPathology
{
    public partial class HisIcdSkinPathologyDAO : EntityBase
    {
        private HisIcdSkinPathologyCreate CreateWorker
        {
            get
            {
                return (HisIcdSkinPathologyCreate)Worker.Get<HisIcdSkinPathologyCreate>();
            }
        }
        private HisIcdSkinPathologyUpdate UpdateWorker
        {
            get
            {
                return (HisIcdSkinPathologyUpdate)Worker.Get<HisIcdSkinPathologyUpdate>();
            }
        }
        private HisIcdSkinPathologyDelete DeleteWorker
        {
            get
            {
                return (HisIcdSkinPathologyDelete)Worker.Get<HisIcdSkinPathologyDelete>();
            }
        }
        private HisIcdSkinPathologyTruncate TruncateWorker
        {
            get
            {
                return (HisIcdSkinPathologyTruncate)Worker.Get<HisIcdSkinPathologyTruncate>();
            }
        }
        private HisIcdSkinPathologyGet GetWorker
        {
            get
            {
                return (HisIcdSkinPathologyGet)Worker.Get<HisIcdSkinPathologyGet>();
            }
        }
        private HisIcdSkinPathologyCheck CheckWorker
        {
            get
            {
                return (HisIcdSkinPathologyCheck)Worker.Get<HisIcdSkinPathologyCheck>();
            }
        }

        public bool Create(HIS_ICD_SKIN_PATHOLOGY data)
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

        public bool CreateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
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

        public bool Update(HIS_ICD_SKIN_PATHOLOGY data)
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

        public bool UpdateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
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

        public bool Delete(HIS_ICD_SKIN_PATHOLOGY data)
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

        public bool DeleteList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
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

        public bool Truncate(HIS_ICD_SKIN_PATHOLOGY data)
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

        public bool TruncateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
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

        public List<HIS_ICD_SKIN_PATHOLOGY> Get(HisIcdSkinPathologySO search, CommonParam param)
        {
            List<HIS_ICD_SKIN_PATHOLOGY> result = new List<HIS_ICD_SKIN_PATHOLOGY>();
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

        public HIS_ICD_SKIN_PATHOLOGY GetById(long id, HisIcdSkinPathologySO search)
        {
            HIS_ICD_SKIN_PATHOLOGY result = null;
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
