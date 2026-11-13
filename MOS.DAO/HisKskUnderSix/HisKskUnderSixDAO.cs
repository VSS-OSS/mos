using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskUnderSix
{
    public partial class HisKskUnderSixDAO : EntityBase
    {
        private HisKskUnderSixCreate CreateWorker
        {
            get
            {
                return (HisKskUnderSixCreate)Worker.Get<HisKskUnderSixCreate>();
            }
        }
        private HisKskUnderSixUpdate UpdateWorker
        {
            get
            {
                return (HisKskUnderSixUpdate)Worker.Get<HisKskUnderSixUpdate>();
            }
        }
        private HisKskUnderSixDelete DeleteWorker
        {
            get
            {
                return (HisKskUnderSixDelete)Worker.Get<HisKskUnderSixDelete>();
            }
        }
        private HisKskUnderSixTruncate TruncateWorker
        {
            get
            {
                return (HisKskUnderSixTruncate)Worker.Get<HisKskUnderSixTruncate>();
            }
        }
        private HisKskUnderSixGet GetWorker
        {
            get
            {
                return (HisKskUnderSixGet)Worker.Get<HisKskUnderSixGet>();
            }
        }
        private HisKskUnderSixCheck CheckWorker
        {
            get
            {
                return (HisKskUnderSixCheck)Worker.Get<HisKskUnderSixCheck>();
            }
        }

        public bool Create(HIS_KSK_UNDER_SIX data)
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

        public bool CreateList(List<HIS_KSK_UNDER_SIX> listData)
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

        public bool Update(HIS_KSK_UNDER_SIX data)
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

        public bool UpdateList(List<HIS_KSK_UNDER_SIX> listData)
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

        public bool Delete(HIS_KSK_UNDER_SIX data)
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

        public bool DeleteList(List<HIS_KSK_UNDER_SIX> listData)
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

        public bool Truncate(HIS_KSK_UNDER_SIX data)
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

        public bool TruncateList(List<HIS_KSK_UNDER_SIX> listData)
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

        public List<HIS_KSK_UNDER_SIX> Get(HisKskUnderSixSO search, CommonParam param)
        {
            List<HIS_KSK_UNDER_SIX> result = new List<HIS_KSK_UNDER_SIX>();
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

        public HIS_KSK_UNDER_SIX GetById(long id, HisKskUnderSixSO search)
        {
            HIS_KSK_UNDER_SIX result = null;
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
