using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSupportRequestFile
{
    public partial class HisSupportRequestFileDAO : EntityBase
    {
        private HisSupportRequestFileCreate CreateWorker
        {
            get
            {
                return (HisSupportRequestFileCreate)Worker.Get<HisSupportRequestFileCreate>();
            }
        }
        private HisSupportRequestFileUpdate UpdateWorker
        {
            get
            {
                return (HisSupportRequestFileUpdate)Worker.Get<HisSupportRequestFileUpdate>();
            }
        }
        private HisSupportRequestFileDelete DeleteWorker
        {
            get
            {
                return (HisSupportRequestFileDelete)Worker.Get<HisSupportRequestFileDelete>();
            }
        }
        private HisSupportRequestFileTruncate TruncateWorker
        {
            get
            {
                return (HisSupportRequestFileTruncate)Worker.Get<HisSupportRequestFileTruncate>();
            }
        }
        private HisSupportRequestFileGet GetWorker
        {
            get
            {
                return (HisSupportRequestFileGet)Worker.Get<HisSupportRequestFileGet>();
            }
        }
        private HisSupportRequestFileCheck CheckWorker
        {
            get
            {
                return (HisSupportRequestFileCheck)Worker.Get<HisSupportRequestFileCheck>();
            }
        }

        public bool Create(HIS_SUPPORT_REQUEST_FILE data)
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

        public bool CreateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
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

        public bool Update(HIS_SUPPORT_REQUEST_FILE data)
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

        public bool UpdateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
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

        public bool Delete(HIS_SUPPORT_REQUEST_FILE data)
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

        public bool DeleteList(List<HIS_SUPPORT_REQUEST_FILE> listData)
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

        public bool Truncate(HIS_SUPPORT_REQUEST_FILE data)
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

        public bool TruncateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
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

        public List<HIS_SUPPORT_REQUEST_FILE> Get(HisSupportRequestFileSO search, CommonParam param)
        {
            List<HIS_SUPPORT_REQUEST_FILE> result = new List<HIS_SUPPORT_REQUEST_FILE>();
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

        public HIS_SUPPORT_REQUEST_FILE GetById(long id, HisSupportRequestFileSO search)
        {
            HIS_SUPPORT_REQUEST_FILE result = null;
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
