using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBltyPreparations
{
    public partial class HisBltyPreparationsDAO : EntityBase
    {
        private HisBltyPreparationsCreate CreateWorker
        {
            get
            {
                return (HisBltyPreparationsCreate)Worker.Get<HisBltyPreparationsCreate>();
            }
        }
        private HisBltyPreparationsUpdate UpdateWorker
        {
            get
            {
                return (HisBltyPreparationsUpdate)Worker.Get<HisBltyPreparationsUpdate>();
            }
        }
        private HisBltyPreparationsDelete DeleteWorker
        {
            get
            {
                return (HisBltyPreparationsDelete)Worker.Get<HisBltyPreparationsDelete>();
            }
        }
        private HisBltyPreparationsTruncate TruncateWorker
        {
            get
            {
                return (HisBltyPreparationsTruncate)Worker.Get<HisBltyPreparationsTruncate>();
            }
        }
        private HisBltyPreparationsGet GetWorker
        {
            get
            {
                return (HisBltyPreparationsGet)Worker.Get<HisBltyPreparationsGet>();
            }
        }
        private HisBltyPreparationsCheck CheckWorker
        {
            get
            {
                return (HisBltyPreparationsCheck)Worker.Get<HisBltyPreparationsCheck>();
            }
        }

        public bool Create(HIS_BLTY_PREPARATIONS data)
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

        public bool CreateList(List<HIS_BLTY_PREPARATIONS> listData)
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

        public bool Update(HIS_BLTY_PREPARATIONS data)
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

        public bool UpdateList(List<HIS_BLTY_PREPARATIONS> listData)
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

        public bool Delete(HIS_BLTY_PREPARATIONS data)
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

        public bool DeleteList(List<HIS_BLTY_PREPARATIONS> listData)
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

        public bool Truncate(HIS_BLTY_PREPARATIONS data)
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

        public bool TruncateList(List<HIS_BLTY_PREPARATIONS> listData)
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

        public List<HIS_BLTY_PREPARATIONS> Get(HisBltyPreparationsSO search, CommonParam param)
        {
            List<HIS_BLTY_PREPARATIONS> result = new List<HIS_BLTY_PREPARATIONS>();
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

        public HIS_BLTY_PREPARATIONS GetById(long id, HisBltyPreparationsSO search)
        {
            HIS_BLTY_PREPARATIONS result = null;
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
