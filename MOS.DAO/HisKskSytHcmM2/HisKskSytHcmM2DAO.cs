using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskSytHcmM2
{
    public partial class HisKskSytHcmM2DAO : EntityBase
    {
        private HisKskSytHcmM2Create CreateWorker
        {
            get
            {
                return (HisKskSytHcmM2Create)Worker.Get<HisKskSytHcmM2Create>();
            }
        }
        private HisKskSytHcmM2Update UpdateWorker
        {
            get
            {
                return (HisKskSytHcmM2Update)Worker.Get<HisKskSytHcmM2Update>();
            }
        }
        private HisKskSytHcmM2Delete DeleteWorker
        {
            get
            {
                return (HisKskSytHcmM2Delete)Worker.Get<HisKskSytHcmM2Delete>();
            }
        }
        private HisKskSytHcmM2Truncate TruncateWorker
        {
            get
            {
                return (HisKskSytHcmM2Truncate)Worker.Get<HisKskSytHcmM2Truncate>();
            }
        }
        private HisKskSytHcmM2Get GetWorker
        {
            get
            {
                return (HisKskSytHcmM2Get)Worker.Get<HisKskSytHcmM2Get>();
            }
        }
        private HisKskSytHcmM2Check CheckWorker
        {
            get
            {
                return (HisKskSytHcmM2Check)Worker.Get<HisKskSytHcmM2Check>();
            }
        }

        public bool Create(HIS_KSK_SYT_HCM_M2 data)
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

        public bool CreateList(List<HIS_KSK_SYT_HCM_M2> listData)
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

        public bool Update(HIS_KSK_SYT_HCM_M2 data)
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

        public bool UpdateList(List<HIS_KSK_SYT_HCM_M2> listData)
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

        public bool Delete(HIS_KSK_SYT_HCM_M2 data)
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

        public bool DeleteList(List<HIS_KSK_SYT_HCM_M2> listData)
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

        public bool Truncate(HIS_KSK_SYT_HCM_M2 data)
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

        public bool TruncateList(List<HIS_KSK_SYT_HCM_M2> listData)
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

        public List<HIS_KSK_SYT_HCM_M2> Get(HisKskSytHcmM2SO search, CommonParam param)
        {
            List<HIS_KSK_SYT_HCM_M2> result = new List<HIS_KSK_SYT_HCM_M2>();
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

        public HIS_KSK_SYT_HCM_M2 GetById(long id, HisKskSytHcmM2SO search)
        {
            HIS_KSK_SYT_HCM_M2 result = null;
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
