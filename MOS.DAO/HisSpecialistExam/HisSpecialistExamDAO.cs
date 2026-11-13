using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSpecialistExam
{
    public partial class HisSpecialistExamDAO : EntityBase
    {
        private HisSpecialistExamCreate CreateWorker
        {
            get
            {
                return (HisSpecialistExamCreate)Worker.Get<HisSpecialistExamCreate>();
            }
        }
        private HisSpecialistExamUpdate UpdateWorker
        {
            get
            {
                return (HisSpecialistExamUpdate)Worker.Get<HisSpecialistExamUpdate>();
            }
        }
        private HisSpecialistExamDelete DeleteWorker
        {
            get
            {
                return (HisSpecialistExamDelete)Worker.Get<HisSpecialistExamDelete>();
            }
        }
        private HisSpecialistExamTruncate TruncateWorker
        {
            get
            {
                return (HisSpecialistExamTruncate)Worker.Get<HisSpecialistExamTruncate>();
            }
        }
        private HisSpecialistExamGet GetWorker
        {
            get
            {
                return (HisSpecialistExamGet)Worker.Get<HisSpecialistExamGet>();
            }
        }
        private HisSpecialistExamCheck CheckWorker
        {
            get
            {
                return (HisSpecialistExamCheck)Worker.Get<HisSpecialistExamCheck>();
            }
        }

        public bool Create(HIS_SPECIALIST_EXAM data)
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

        public bool CreateList(List<HIS_SPECIALIST_EXAM> listData)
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

        public bool Update(HIS_SPECIALIST_EXAM data)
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

        public bool UpdateList(List<HIS_SPECIALIST_EXAM> listData)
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

        public bool Delete(HIS_SPECIALIST_EXAM data)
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

        public bool DeleteList(List<HIS_SPECIALIST_EXAM> listData)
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

        public bool Truncate(HIS_SPECIALIST_EXAM data)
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

        public bool TruncateList(List<HIS_SPECIALIST_EXAM> listData)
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

        public List<HIS_SPECIALIST_EXAM> Get(HisSpecialistExamSO search, CommonParam param)
        {
            List<HIS_SPECIALIST_EXAM> result = new List<HIS_SPECIALIST_EXAM>();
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

        public HIS_SPECIALIST_EXAM GetById(long id, HisSpecialistExamSO search)
        {
            HIS_SPECIALIST_EXAM result = null;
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
