using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBankOauth
{
    public partial class HisBankOauthDAO : EntityBase
    {
        private HisBankOauthCreate CreateWorker
        {
            get
            {
                return (HisBankOauthCreate)Worker.Get<HisBankOauthCreate>();
            }
        }
        private HisBankOauthUpdate UpdateWorker
        {
            get
            {
                return (HisBankOauthUpdate)Worker.Get<HisBankOauthUpdate>();
            }
        }
        private HisBankOauthDelete DeleteWorker
        {
            get
            {
                return (HisBankOauthDelete)Worker.Get<HisBankOauthDelete>();
            }
        }
        private HisBankOauthTruncate TruncateWorker
        {
            get
            {
                return (HisBankOauthTruncate)Worker.Get<HisBankOauthTruncate>();
            }
        }
        private HisBankOauthGet GetWorker
        {
            get
            {
                return (HisBankOauthGet)Worker.Get<HisBankOauthGet>();
            }
        }
        private HisBankOauthCheck CheckWorker
        {
            get
            {
                return (HisBankOauthCheck)Worker.Get<HisBankOauthCheck>();
            }
        }

        public bool Create(HIS_BANK_OAUTH data)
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

        public bool CreateList(List<HIS_BANK_OAUTH> listData)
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

        public bool Update(HIS_BANK_OAUTH data)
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

        public bool UpdateList(List<HIS_BANK_OAUTH> listData)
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

        public bool Delete(HIS_BANK_OAUTH data)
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

        public bool DeleteList(List<HIS_BANK_OAUTH> listData)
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

        public bool Truncate(HIS_BANK_OAUTH data)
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

        public bool TruncateList(List<HIS_BANK_OAUTH> listData)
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

        public List<HIS_BANK_OAUTH> Get(HisBankOauthSO search, CommonParam param)
        {
            List<HIS_BANK_OAUTH> result = new List<HIS_BANK_OAUTH>();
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

        public HIS_BANK_OAUTH GetById(long id, HisBankOauthSO search)
        {
            HIS_BANK_OAUTH result = null;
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
