using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    public partial class HisEcdsDiseaseCaseDAO : EntityBase
    {
        private HisEcdsDiseaseCaseCreate CreateWorker
        {
            get
            {
                return (HisEcdsDiseaseCaseCreate)Worker.Get<HisEcdsDiseaseCaseCreate>();
            }
        }
        private HisEcdsDiseaseCaseUpdate UpdateWorker
        {
            get
            {
                return (HisEcdsDiseaseCaseUpdate)Worker.Get<HisEcdsDiseaseCaseUpdate>();
            }
        }
        private HisEcdsDiseaseCaseDelete DeleteWorker
        {
            get
            {
                return (HisEcdsDiseaseCaseDelete)Worker.Get<HisEcdsDiseaseCaseDelete>();
            }
        }
        private HisEcdsDiseaseCaseTruncate TruncateWorker
        {
            get
            {
                return (HisEcdsDiseaseCaseTruncate)Worker.Get<HisEcdsDiseaseCaseTruncate>();
            }
        }
        private HisEcdsDiseaseCaseGet GetWorker
        {
            get
            {
                return (HisEcdsDiseaseCaseGet)Worker.Get<HisEcdsDiseaseCaseGet>();
            }
        }
        private HisEcdsDiseaseCaseCheck CheckWorker
        {
            get
            {
                return (HisEcdsDiseaseCaseCheck)Worker.Get<HisEcdsDiseaseCaseCheck>();
            }
        }

        public bool Create(HIS_ECDS_DISEASE_CASE data)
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

        public bool CreateList(List<HIS_ECDS_DISEASE_CASE> listData)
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

        public bool Update(HIS_ECDS_DISEASE_CASE data)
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

        public bool UpdateList(List<HIS_ECDS_DISEASE_CASE> listData)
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

        public bool Delete(HIS_ECDS_DISEASE_CASE data)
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

        public bool DeleteList(List<HIS_ECDS_DISEASE_CASE> listData)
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

        public bool Truncate(HIS_ECDS_DISEASE_CASE data)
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

        public bool TruncateList(List<HIS_ECDS_DISEASE_CASE> listData)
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

        public List<HIS_ECDS_DISEASE_CASE> Get(HisEcdsDiseaseCaseSO search, CommonParam param)
        {
            List<HIS_ECDS_DISEASE_CASE> result = new List<HIS_ECDS_DISEASE_CASE>();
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

        public HIS_ECDS_DISEASE_CASE GetById(long id, HisEcdsDiseaseCaseSO search)
        {
            HIS_ECDS_DISEASE_CASE result = null;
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
