using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisRegimenTemp
{
    public partial class HisRegimenTempDAO : EntityBase
    {
        private HisRegimenTempCreate CreateWorker
        {
            get
            {
                return (HisRegimenTempCreate)Worker.Get<HisRegimenTempCreate>();
            }
        }
        private HisRegimenTempUpdate UpdateWorker
        {
            get
            {
                return (HisRegimenTempUpdate)Worker.Get<HisRegimenTempUpdate>();
            }
        }
        private HisRegimenTempDelete DeleteWorker
        {
            get
            {
                return (HisRegimenTempDelete)Worker.Get<HisRegimenTempDelete>();
            }
        }
        private HisRegimenTempTruncate TruncateWorker
        {
            get
            {
                return (HisRegimenTempTruncate)Worker.Get<HisRegimenTempTruncate>();
            }
        }
        private HisRegimenTempGet GetWorker
        {
            get
            {
                return (HisRegimenTempGet)Worker.Get<HisRegimenTempGet>();
            }
        }
        private HisRegimenTempCheck CheckWorker
        {
            get
            {
                return (HisRegimenTempCheck)Worker.Get<HisRegimenTempCheck>();
            }
        }

        public bool Create(HIS_REGIMEN_TEMP data)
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

        public bool CreateList(List<HIS_REGIMEN_TEMP> listData)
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

        public bool Update(HIS_REGIMEN_TEMP data)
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

        public bool UpdateList(List<HIS_REGIMEN_TEMP> listData)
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

        public bool Delete(HIS_REGIMEN_TEMP data)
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

        public bool DeleteList(List<HIS_REGIMEN_TEMP> listData)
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

        public bool Truncate(HIS_REGIMEN_TEMP data)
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

        public bool TruncateList(List<HIS_REGIMEN_TEMP> listData)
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

        public List<HIS_REGIMEN_TEMP> Get(HisRegimenTempSO search, CommonParam param)
        {
            List<HIS_REGIMEN_TEMP> result = new List<HIS_REGIMEN_TEMP>();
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

        public HIS_REGIMEN_TEMP GetById(long id, HisRegimenTempSO search)
        {
            HIS_REGIMEN_TEMP result = null;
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
