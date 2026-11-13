using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskSytHcm
{
    public partial class HisKskSytHcmDAO : EntityBase
    {
        private HisKskSytHcmCreate CreateWorker
        {
            get
            {
                return (HisKskSytHcmCreate)Worker.Get<HisKskSytHcmCreate>();
            }
        }
        private HisKskSytHcmUpdate UpdateWorker
        {
            get
            {
                return (HisKskSytHcmUpdate)Worker.Get<HisKskSytHcmUpdate>();
            }
        }
        private HisKskSytHcmDelete DeleteWorker
        {
            get
            {
                return (HisKskSytHcmDelete)Worker.Get<HisKskSytHcmDelete>();
            }
        }
        private HisKskSytHcmTruncate TruncateWorker
        {
            get
            {
                return (HisKskSytHcmTruncate)Worker.Get<HisKskSytHcmTruncate>();
            }
        }
        private HisKskSytHcmGet GetWorker
        {
            get
            {
                return (HisKskSytHcmGet)Worker.Get<HisKskSytHcmGet>();
            }
        }
        private HisKskSytHcmCheck CheckWorker
        {
            get
            {
                return (HisKskSytHcmCheck)Worker.Get<HisKskSytHcmCheck>();
            }
        }

        public bool Create(HIS_KSK_SYT_HCM data)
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

        public bool CreateList(List<HIS_KSK_SYT_HCM> listData)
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

        public bool Update(HIS_KSK_SYT_HCM data)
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

        public bool UpdateList(List<HIS_KSK_SYT_HCM> listData)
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

        public bool Delete(HIS_KSK_SYT_HCM data)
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

        public bool DeleteList(List<HIS_KSK_SYT_HCM> listData)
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

        public bool Truncate(HIS_KSK_SYT_HCM data)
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

        public bool TruncateList(List<HIS_KSK_SYT_HCM> listData)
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

        public List<HIS_KSK_SYT_HCM> Get(HisKskSytHcmSO search, CommonParam param)
        {
            List<HIS_KSK_SYT_HCM> result = new List<HIS_KSK_SYT_HCM>();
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

        public HIS_KSK_SYT_HCM GetById(long id, HisKskSytHcmSO search)
        {
            HIS_KSK_SYT_HCM result = null;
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
