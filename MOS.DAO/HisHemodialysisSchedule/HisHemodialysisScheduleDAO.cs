using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHemodialysisSchedule
{
    public partial class HisHemodialysisScheduleDAO : EntityBase
    {
        private HisHemodialysisScheduleCreate CreateWorker
        {
            get
            {
                return (HisHemodialysisScheduleCreate)Worker.Get<HisHemodialysisScheduleCreate>();
            }
        }
        private HisHemodialysisScheduleUpdate UpdateWorker
        {
            get
            {
                return (HisHemodialysisScheduleUpdate)Worker.Get<HisHemodialysisScheduleUpdate>();
            }
        }
        private HisHemodialysisScheduleDelete DeleteWorker
        {
            get
            {
                return (HisHemodialysisScheduleDelete)Worker.Get<HisHemodialysisScheduleDelete>();
            }
        }
        private HisHemodialysisScheduleTruncate TruncateWorker
        {
            get
            {
                return (HisHemodialysisScheduleTruncate)Worker.Get<HisHemodialysisScheduleTruncate>();
            }
        }
        private HisHemodialysisScheduleGet GetWorker
        {
            get
            {
                return (HisHemodialysisScheduleGet)Worker.Get<HisHemodialysisScheduleGet>();
            }
        }
        private HisHemodialysisScheduleCheck CheckWorker
        {
            get
            {
                return (HisHemodialysisScheduleCheck)Worker.Get<HisHemodialysisScheduleCheck>();
            }
        }

        public bool Create(HIS_HEMODIALYSIS_SCHEDULE data)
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

        public bool CreateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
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

        public bool Update(HIS_HEMODIALYSIS_SCHEDULE data)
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

        public bool UpdateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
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

        public bool Delete(HIS_HEMODIALYSIS_SCHEDULE data)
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

        public bool DeleteList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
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

        public bool Truncate(HIS_HEMODIALYSIS_SCHEDULE data)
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

        public bool TruncateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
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

        public List<HIS_HEMODIALYSIS_SCHEDULE> Get(HisHemodialysisScheduleSO search, CommonParam param)
        {
            List<HIS_HEMODIALYSIS_SCHEDULE> result = new List<HIS_HEMODIALYSIS_SCHEDULE>();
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

        public List<V_HIS_HEMODIALYSIS_SCHEDULE> GetView(HisHemodialysisScheduleSO search, CommonParam param)
        {
            List<V_HIS_HEMODIALYSIS_SCHEDULE> result = new List<V_HIS_HEMODIALYSIS_SCHEDULE>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public HIS_HEMODIALYSIS_SCHEDULE GetById(long id, HisHemodialysisScheduleSO search)
        {
            HIS_HEMODIALYSIS_SCHEDULE result = null;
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
