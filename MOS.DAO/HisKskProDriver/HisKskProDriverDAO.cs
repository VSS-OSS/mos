using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskProDriver
{
    public partial class HisKskProDriverDAO : EntityBase
    {
        private HisKskProDriverCreate CreateWorker
        {
            get
            {
                return (HisKskProDriverCreate)Worker.Get<HisKskProDriverCreate>();
            }
        }
        private HisKskProDriverUpdate UpdateWorker
        {
            get
            {
                return (HisKskProDriverUpdate)Worker.Get<HisKskProDriverUpdate>();
            }
        }
        private HisKskProDriverDelete DeleteWorker
        {
            get
            {
                return (HisKskProDriverDelete)Worker.Get<HisKskProDriverDelete>();
            }
        }
        private HisKskProDriverTruncate TruncateWorker
        {
            get
            {
                return (HisKskProDriverTruncate)Worker.Get<HisKskProDriverTruncate>();
            }
        }
        private HisKskProDriverGet GetWorker
        {
            get
            {
                return (HisKskProDriverGet)Worker.Get<HisKskProDriverGet>();
            }
        }
        private HisKskProDriverCheck CheckWorker
        {
            get
            {
                return (HisKskProDriverCheck)Worker.Get<HisKskProDriverCheck>();
            }
        }

        public bool Create(HIS_KSK_PRO_DRIVER data)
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

        public bool CreateList(List<HIS_KSK_PRO_DRIVER> listData)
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

        public bool Update(HIS_KSK_PRO_DRIVER data)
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

        public bool UpdateList(List<HIS_KSK_PRO_DRIVER> listData)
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

        public bool Delete(HIS_KSK_PRO_DRIVER data)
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

        public bool DeleteList(List<HIS_KSK_PRO_DRIVER> listData)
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

        public bool Truncate(HIS_KSK_PRO_DRIVER data)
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

        public bool TruncateList(List<HIS_KSK_PRO_DRIVER> listData)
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

        public List<HIS_KSK_PRO_DRIVER> Get(HisKskProDriverSO search, CommonParam param)
        {
            List<HIS_KSK_PRO_DRIVER> result = new List<HIS_KSK_PRO_DRIVER>();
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

        public HIS_KSK_PRO_DRIVER GetById(long id, HisKskProDriverSO search)
        {
            HIS_KSK_PRO_DRIVER result = null;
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
