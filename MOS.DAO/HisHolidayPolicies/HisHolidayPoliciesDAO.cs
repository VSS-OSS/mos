using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHolidayPolicies
{
    public partial class HisHolidayPoliciesDAO : EntityBase
    {
        private HisHolidayPoliciesCreate CreateWorker
        {
            get
            {
                return (HisHolidayPoliciesCreate)Worker.Get<HisHolidayPoliciesCreate>();
            }
        }
        private HisHolidayPoliciesUpdate UpdateWorker
        {
            get
            {
                return (HisHolidayPoliciesUpdate)Worker.Get<HisHolidayPoliciesUpdate>();
            }
        }
        private HisHolidayPoliciesDelete DeleteWorker
        {
            get
            {
                return (HisHolidayPoliciesDelete)Worker.Get<HisHolidayPoliciesDelete>();
            }
        }
        private HisHolidayPoliciesTruncate TruncateWorker
        {
            get
            {
                return (HisHolidayPoliciesTruncate)Worker.Get<HisHolidayPoliciesTruncate>();
            }
        }
        private HisHolidayPoliciesGet GetWorker
        {
            get
            {
                return (HisHolidayPoliciesGet)Worker.Get<HisHolidayPoliciesGet>();
            }
        }
        private HisHolidayPoliciesCheck CheckWorker
        {
            get
            {
                return (HisHolidayPoliciesCheck)Worker.Get<HisHolidayPoliciesCheck>();
            }
        }

        public bool Create(HIS_HOLIDAY_POLICIES data)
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

        public bool CreateList(List<HIS_HOLIDAY_POLICIES> listData)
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

        public bool Update(HIS_HOLIDAY_POLICIES data)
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

        public bool UpdateList(List<HIS_HOLIDAY_POLICIES> listData)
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

        public bool Delete(HIS_HOLIDAY_POLICIES data)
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

        public bool DeleteList(List<HIS_HOLIDAY_POLICIES> listData)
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

        public bool Truncate(HIS_HOLIDAY_POLICIES data)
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

        public bool TruncateList(List<HIS_HOLIDAY_POLICIES> listData)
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

        public List<HIS_HOLIDAY_POLICIES> Get(HisHolidayPoliciesSO search, CommonParam param)
        {
            List<HIS_HOLIDAY_POLICIES> result = new List<HIS_HOLIDAY_POLICIES>();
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

        public HIS_HOLIDAY_POLICIES GetById(long id, HisHolidayPoliciesSO search)
        {
            HIS_HOLIDAY_POLICIES result = null;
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
