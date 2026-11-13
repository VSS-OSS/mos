using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisExpMedimateUsed
{
    public partial class HisExpMedimateUsedDAO : EntityBase
    {
        private HisExpMedimateUsedCreate CreateWorker
        {
            get
            {
                return (HisExpMedimateUsedCreate)Worker.Get<HisExpMedimateUsedCreate>();
            }
        }
        private HisExpMedimateUsedUpdate UpdateWorker
        {
            get
            {
                return (HisExpMedimateUsedUpdate)Worker.Get<HisExpMedimateUsedUpdate>();
            }
        }
        private HisExpMedimateUsedDelete DeleteWorker
        {
            get
            {
                return (HisExpMedimateUsedDelete)Worker.Get<HisExpMedimateUsedDelete>();
            }
        }
        private HisExpMedimateUsedTruncate TruncateWorker
        {
            get
            {
                return (HisExpMedimateUsedTruncate)Worker.Get<HisExpMedimateUsedTruncate>();
            }
        }
        private HisExpMedimateUsedGet GetWorker
        {
            get
            {
                return (HisExpMedimateUsedGet)Worker.Get<HisExpMedimateUsedGet>();
            }
        }
        private HisExpMedimateUsedCheck CheckWorker
        {
            get
            {
                return (HisExpMedimateUsedCheck)Worker.Get<HisExpMedimateUsedCheck>();
            }
        }

        public bool Create(HIS_EXP_MEDIMATE_USED data)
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

        public bool CreateList(List<HIS_EXP_MEDIMATE_USED> listData)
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

        public bool Update(HIS_EXP_MEDIMATE_USED data)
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

        public bool UpdateList(List<HIS_EXP_MEDIMATE_USED> listData)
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

        public bool Delete(HIS_EXP_MEDIMATE_USED data)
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

        public bool DeleteList(List<HIS_EXP_MEDIMATE_USED> listData)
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

        public bool Truncate(HIS_EXP_MEDIMATE_USED data)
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

        public bool TruncateList(List<HIS_EXP_MEDIMATE_USED> listData)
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

        public List<HIS_EXP_MEDIMATE_USED> Get(HisExpMedimateUsedSO search, CommonParam param)
        {
            List<HIS_EXP_MEDIMATE_USED> result = new List<HIS_EXP_MEDIMATE_USED>();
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

        public HIS_EXP_MEDIMATE_USED GetById(long id, HisExpMedimateUsedSO search)
        {
            HIS_EXP_MEDIMATE_USED result = null;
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
