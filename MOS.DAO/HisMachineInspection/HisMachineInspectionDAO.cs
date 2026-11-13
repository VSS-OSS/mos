using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMachineInspection
{
    public partial class HisMachineInspectionDAO : EntityBase
    {
        private HisMachineInspectionCreate CreateWorker
        {
            get
            {
                return (HisMachineInspectionCreate)Worker.Get<HisMachineInspectionCreate>();
            }
        }
        private HisMachineInspectionUpdate UpdateWorker
        {
            get
            {
                return (HisMachineInspectionUpdate)Worker.Get<HisMachineInspectionUpdate>();
            }
        }
        private HisMachineInspectionDelete DeleteWorker
        {
            get
            {
                return (HisMachineInspectionDelete)Worker.Get<HisMachineInspectionDelete>();
            }
        }
        private HisMachineInspectionTruncate TruncateWorker
        {
            get
            {
                return (HisMachineInspectionTruncate)Worker.Get<HisMachineInspectionTruncate>();
            }
        }
        private HisMachineInspectionGet GetWorker
        {
            get
            {
                return (HisMachineInspectionGet)Worker.Get<HisMachineInspectionGet>();
            }
        }
        private HisMachineInspectionCheck CheckWorker
        {
            get
            {
                return (HisMachineInspectionCheck)Worker.Get<HisMachineInspectionCheck>();
            }
        }

        public bool Create(HIS_MACHINE_INSPECTION data)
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

        public bool CreateList(List<HIS_MACHINE_INSPECTION> listData)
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

        public bool Update(HIS_MACHINE_INSPECTION data)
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

        public bool UpdateList(List<HIS_MACHINE_INSPECTION> listData)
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

        public bool Delete(HIS_MACHINE_INSPECTION data)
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

        public bool DeleteList(List<HIS_MACHINE_INSPECTION> listData)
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

        public bool Truncate(HIS_MACHINE_INSPECTION data)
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

        public bool TruncateList(List<HIS_MACHINE_INSPECTION> listData)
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

        public List<HIS_MACHINE_INSPECTION> Get(HisMachineInspectionSO search, CommonParam param)
        {
            List<HIS_MACHINE_INSPECTION> result = new List<HIS_MACHINE_INSPECTION>();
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

        public HIS_MACHINE_INSPECTION GetById(long id, HisMachineInspectionSO search)
        {
            HIS_MACHINE_INSPECTION result = null;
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
