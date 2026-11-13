using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBidMetyAdjust
{
    public partial class HisBidMetyAdjustDAO : EntityBase
    {
        private HisBidMetyAdjustCreate CreateWorker
        {
            get
            {
                return (HisBidMetyAdjustCreate)Worker.Get<HisBidMetyAdjustCreate>();
            }
        }
        private HisBidMetyAdjustUpdate UpdateWorker
        {
            get
            {
                return (HisBidMetyAdjustUpdate)Worker.Get<HisBidMetyAdjustUpdate>();
            }
        }
        private HisBidMetyAdjustDelete DeleteWorker
        {
            get
            {
                return (HisBidMetyAdjustDelete)Worker.Get<HisBidMetyAdjustDelete>();
            }
        }
        private HisBidMetyAdjustTruncate TruncateWorker
        {
            get
            {
                return (HisBidMetyAdjustTruncate)Worker.Get<HisBidMetyAdjustTruncate>();
            }
        }
        private HisBidMetyAdjustGet GetWorker
        {
            get
            {
                return (HisBidMetyAdjustGet)Worker.Get<HisBidMetyAdjustGet>();
            }
        }
        private HisBidMetyAdjustCheck CheckWorker
        {
            get
            {
                return (HisBidMetyAdjustCheck)Worker.Get<HisBidMetyAdjustCheck>();
            }
        }

        public bool Create(HIS_BID_METY_ADJUST data)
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

        public bool CreateList(List<HIS_BID_METY_ADJUST> listData)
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

        public bool Update(HIS_BID_METY_ADJUST data)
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

        public bool UpdateList(List<HIS_BID_METY_ADJUST> listData)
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

        public bool Delete(HIS_BID_METY_ADJUST data)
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

        public bool DeleteList(List<HIS_BID_METY_ADJUST> listData)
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

        public bool Truncate(HIS_BID_METY_ADJUST data)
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

        public bool TruncateList(List<HIS_BID_METY_ADJUST> listData)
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

        public List<HIS_BID_METY_ADJUST> Get(HisBidMetyAdjustSO search, CommonParam param)
        {
            List<HIS_BID_METY_ADJUST> result = new List<HIS_BID_METY_ADJUST>();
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

        public HIS_BID_METY_ADJUST GetById(long id, HisBidMetyAdjustSO search)
        {
            HIS_BID_METY_ADJUST result = null;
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
