using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisFundAllocationDt
{
    public partial class HisFundAllocationDtDAO : EntityBase
    {
        private HisFundAllocationDtCreate CreateWorker
        {
            get
            {
                return (HisFundAllocationDtCreate)Worker.Get<HisFundAllocationDtCreate>();
            }
        }
        private HisFundAllocationDtUpdate UpdateWorker
        {
            get
            {
                return (HisFundAllocationDtUpdate)Worker.Get<HisFundAllocationDtUpdate>();
            }
        }
        private HisFundAllocationDtDelete DeleteWorker
        {
            get
            {
                return (HisFundAllocationDtDelete)Worker.Get<HisFundAllocationDtDelete>();
            }
        }
        private HisFundAllocationDtTruncate TruncateWorker
        {
            get
            {
                return (HisFundAllocationDtTruncate)Worker.Get<HisFundAllocationDtTruncate>();
            }
        }
        private HisFundAllocationDtGet GetWorker
        {
            get
            {
                return (HisFundAllocationDtGet)Worker.Get<HisFundAllocationDtGet>();
            }
        }
        private HisFundAllocationDtCheck CheckWorker
        {
            get
            {
                return (HisFundAllocationDtCheck)Worker.Get<HisFundAllocationDtCheck>();
            }
        }

        public bool Create(HIS_FUND_ALLOCATION_DT data)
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

        public bool CreateList(List<HIS_FUND_ALLOCATION_DT> listData)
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

        public bool Update(HIS_FUND_ALLOCATION_DT data)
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

        public bool UpdateList(List<HIS_FUND_ALLOCATION_DT> listData)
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

        public bool Delete(HIS_FUND_ALLOCATION_DT data)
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

        public bool DeleteList(List<HIS_FUND_ALLOCATION_DT> listData)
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

        public bool Truncate(HIS_FUND_ALLOCATION_DT data)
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

        public bool TruncateList(List<HIS_FUND_ALLOCATION_DT> listData)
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

        public List<HIS_FUND_ALLOCATION_DT> Get(HisFundAllocationDtSO search, CommonParam param)
        {
            List<HIS_FUND_ALLOCATION_DT> result = new List<HIS_FUND_ALLOCATION_DT>();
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

        public HIS_FUND_ALLOCATION_DT GetById(long id, HisFundAllocationDtSO search)
        {
            HIS_FUND_ALLOCATION_DT result = null;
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
