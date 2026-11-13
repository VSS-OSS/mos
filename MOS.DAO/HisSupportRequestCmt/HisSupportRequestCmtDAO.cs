using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSupportRequestCmt
{
    public partial class HisSupportRequestCmtDAO : EntityBase
    {
        private HisSupportRequestCmtCreate CreateWorker
        {
            get
            {
                return (HisSupportRequestCmtCreate)Worker.Get<HisSupportRequestCmtCreate>();
            }
        }
        private HisSupportRequestCmtUpdate UpdateWorker
        {
            get
            {
                return (HisSupportRequestCmtUpdate)Worker.Get<HisSupportRequestCmtUpdate>();
            }
        }
        private HisSupportRequestCmtDelete DeleteWorker
        {
            get
            {
                return (HisSupportRequestCmtDelete)Worker.Get<HisSupportRequestCmtDelete>();
            }
        }
        private HisSupportRequestCmtTruncate TruncateWorker
        {
            get
            {
                return (HisSupportRequestCmtTruncate)Worker.Get<HisSupportRequestCmtTruncate>();
            }
        }
        private HisSupportRequestCmtGet GetWorker
        {
            get
            {
                return (HisSupportRequestCmtGet)Worker.Get<HisSupportRequestCmtGet>();
            }
        }
        private HisSupportRequestCmtCheck CheckWorker
        {
            get
            {
                return (HisSupportRequestCmtCheck)Worker.Get<HisSupportRequestCmtCheck>();
            }
        }

        public bool Create(HIS_SUPPORT_REQUEST_CMT data)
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

        public bool CreateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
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

        public bool Update(HIS_SUPPORT_REQUEST_CMT data)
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

        public bool UpdateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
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

        public bool Delete(HIS_SUPPORT_REQUEST_CMT data)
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

        public bool DeleteList(List<HIS_SUPPORT_REQUEST_CMT> listData)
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

        public bool Truncate(HIS_SUPPORT_REQUEST_CMT data)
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

        public bool TruncateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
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

        public List<HIS_SUPPORT_REQUEST_CMT> Get(HisSupportRequestCmtSO search, CommonParam param)
        {
            List<HIS_SUPPORT_REQUEST_CMT> result = new List<HIS_SUPPORT_REQUEST_CMT>();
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

        public HIS_SUPPORT_REQUEST_CMT GetById(long id, HisSupportRequestCmtSO search)
        {
            HIS_SUPPORT_REQUEST_CMT result = null;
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
