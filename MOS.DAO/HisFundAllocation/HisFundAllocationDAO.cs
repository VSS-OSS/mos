using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisFundAllocation
{
    public partial class HisFundAllocationDAO : EntityBase
    {
        private HisFundAllocationCreate CreateWorker
        {
            get
            {
                return (HisFundAllocationCreate)Worker.Get<HisFundAllocationCreate>();
            }
        }
        private HisFundAllocationUpdate UpdateWorker
        {
            get
            {
                return (HisFundAllocationUpdate)Worker.Get<HisFundAllocationUpdate>();
            }
        }
        private HisFundAllocationDelete DeleteWorker
        {
            get
            {
                return (HisFundAllocationDelete)Worker.Get<HisFundAllocationDelete>();
            }
        }
        private HisFundAllocationTruncate TruncateWorker
        {
            get
            {
                return (HisFundAllocationTruncate)Worker.Get<HisFundAllocationTruncate>();
            }
        }
        private HisFundAllocationGet GetWorker
        {
            get
            {
                return (HisFundAllocationGet)Worker.Get<HisFundAllocationGet>();
            }
        }
        private HisFundAllocationCheck CheckWorker
        {
            get
            {
                return (HisFundAllocationCheck)Worker.Get<HisFundAllocationCheck>();
            }
        }

        public bool Create(HIS_FUND_ALLOCATION data)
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

        public bool CreateList(List<HIS_FUND_ALLOCATION> listData)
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

        public bool Update(HIS_FUND_ALLOCATION data)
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

        public bool UpdateList(List<HIS_FUND_ALLOCATION> listData)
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

        public bool Delete(HIS_FUND_ALLOCATION data)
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

        public bool DeleteList(List<HIS_FUND_ALLOCATION> listData)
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

        public bool Truncate(HIS_FUND_ALLOCATION data)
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

        public bool TruncateList(List<HIS_FUND_ALLOCATION> listData)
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

        public List<HIS_FUND_ALLOCATION> Get(HisFundAllocationSO search, CommonParam param)
        {
            List<HIS_FUND_ALLOCATION> result = new List<HIS_FUND_ALLOCATION>();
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

        public HIS_FUND_ALLOCATION GetById(long id, HisFundAllocationSO search)
        {
            HIS_FUND_ALLOCATION result = null;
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
