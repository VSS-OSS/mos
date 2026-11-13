using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultationReg
{
    public partial class HisConsultationRegDAO : EntityBase
    {
        private HisConsultationRegCreate CreateWorker
        {
            get
            {
                return (HisConsultationRegCreate)Worker.Get<HisConsultationRegCreate>();
            }
        }
        private HisConsultationRegUpdate UpdateWorker
        {
            get
            {
                return (HisConsultationRegUpdate)Worker.Get<HisConsultationRegUpdate>();
            }
        }
        private HisConsultationRegDelete DeleteWorker
        {
            get
            {
                return (HisConsultationRegDelete)Worker.Get<HisConsultationRegDelete>();
            }
        }
        private HisConsultationRegTruncate TruncateWorker
        {
            get
            {
                return (HisConsultationRegTruncate)Worker.Get<HisConsultationRegTruncate>();
            }
        }
        private HisConsultationRegGet GetWorker
        {
            get
            {
                return (HisConsultationRegGet)Worker.Get<HisConsultationRegGet>();
            }
        }
        private HisConsultationRegCheck CheckWorker
        {
            get
            {
                return (HisConsultationRegCheck)Worker.Get<HisConsultationRegCheck>();
            }
        }

        public bool Create(HIS_CONSULTATION_REG data)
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

        public bool CreateList(List<HIS_CONSULTATION_REG> listData)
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

        public bool Update(HIS_CONSULTATION_REG data)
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

        public bool UpdateList(List<HIS_CONSULTATION_REG> listData)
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

        public bool Delete(HIS_CONSULTATION_REG data)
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

        public bool DeleteList(List<HIS_CONSULTATION_REG> listData)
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

        public bool Truncate(HIS_CONSULTATION_REG data)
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

        public bool TruncateList(List<HIS_CONSULTATION_REG> listData)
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

        public List<HIS_CONSULTATION_REG> Get(HisConsultationRegSO search, CommonParam param)
        {
            List<HIS_CONSULTATION_REG> result = new List<HIS_CONSULTATION_REG>();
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

        public HIS_CONSULTATION_REG GetById(long id, HisConsultationRegSO search)
        {
            HIS_CONSULTATION_REG result = null;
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
