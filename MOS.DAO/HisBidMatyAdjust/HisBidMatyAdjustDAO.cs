using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBidMatyAdjust
{
    public partial class HisBidMatyAdjustDAO : EntityBase
    {
        private HisBidMatyAdjustCreate CreateWorker
        {
            get
            {
                return (HisBidMatyAdjustCreate)Worker.Get<HisBidMatyAdjustCreate>();
            }
        }
        private HisBidMatyAdjustUpdate UpdateWorker
        {
            get
            {
                return (HisBidMatyAdjustUpdate)Worker.Get<HisBidMatyAdjustUpdate>();
            }
        }
        private HisBidMatyAdjustDelete DeleteWorker
        {
            get
            {
                return (HisBidMatyAdjustDelete)Worker.Get<HisBidMatyAdjustDelete>();
            }
        }
        private HisBidMatyAdjustTruncate TruncateWorker
        {
            get
            {
                return (HisBidMatyAdjustTruncate)Worker.Get<HisBidMatyAdjustTruncate>();
            }
        }
        private HisBidMatyAdjustGet GetWorker
        {
            get
            {
                return (HisBidMatyAdjustGet)Worker.Get<HisBidMatyAdjustGet>();
            }
        }
        private HisBidMatyAdjustCheck CheckWorker
        {
            get
            {
                return (HisBidMatyAdjustCheck)Worker.Get<HisBidMatyAdjustCheck>();
            }
        }

        public bool Create(HIS_BID_MATY_ADJUST data)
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

        public bool CreateList(List<HIS_BID_MATY_ADJUST> listData)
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

        public bool Update(HIS_BID_MATY_ADJUST data)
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

        public bool UpdateList(List<HIS_BID_MATY_ADJUST> listData)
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

        public bool Delete(HIS_BID_MATY_ADJUST data)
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

        public bool DeleteList(List<HIS_BID_MATY_ADJUST> listData)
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

        public bool Truncate(HIS_BID_MATY_ADJUST data)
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

        public bool TruncateList(List<HIS_BID_MATY_ADJUST> listData)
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

        public List<HIS_BID_MATY_ADJUST> Get(HisBidMatyAdjustSO search, CommonParam param)
        {
            List<HIS_BID_MATY_ADJUST> result = new List<HIS_BID_MATY_ADJUST>();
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

        public HIS_BID_MATY_ADJUST GetById(long id, HisBidMatyAdjustSO search)
        {
            HIS_BID_MATY_ADJUST result = null;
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
