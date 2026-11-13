using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDiseaseDetailResult
{
    public partial class HisDiseaseDetailResultDAO : EntityBase
    {
        private HisDiseaseDetailResultCreate CreateWorker
        {
            get
            {
                return (HisDiseaseDetailResultCreate)Worker.Get<HisDiseaseDetailResultCreate>();
            }
        }
        private HisDiseaseDetailResultUpdate UpdateWorker
        {
            get
            {
                return (HisDiseaseDetailResultUpdate)Worker.Get<HisDiseaseDetailResultUpdate>();
            }
        }
        private HisDiseaseDetailResultDelete DeleteWorker
        {
            get
            {
                return (HisDiseaseDetailResultDelete)Worker.Get<HisDiseaseDetailResultDelete>();
            }
        }
        private HisDiseaseDetailResultTruncate TruncateWorker
        {
            get
            {
                return (HisDiseaseDetailResultTruncate)Worker.Get<HisDiseaseDetailResultTruncate>();
            }
        }
        private HisDiseaseDetailResultGet GetWorker
        {
            get
            {
                return (HisDiseaseDetailResultGet)Worker.Get<HisDiseaseDetailResultGet>();
            }
        }
        private HisDiseaseDetailResultCheck CheckWorker
        {
            get
            {
                return (HisDiseaseDetailResultCheck)Worker.Get<HisDiseaseDetailResultCheck>();
            }
        }

        public bool Create(HIS_DISEASE_DETAIL_RESULT data)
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

        public bool CreateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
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

        public bool Update(HIS_DISEASE_DETAIL_RESULT data)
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

        public bool UpdateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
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

        public bool Delete(HIS_DISEASE_DETAIL_RESULT data)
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

        public bool DeleteList(List<HIS_DISEASE_DETAIL_RESULT> listData)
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

        public bool Truncate(HIS_DISEASE_DETAIL_RESULT data)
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

        public bool TruncateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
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

        public List<HIS_DISEASE_DETAIL_RESULT> Get(HisDiseaseDetailResultSO search, CommonParam param)
        {
            List<HIS_DISEASE_DETAIL_RESULT> result = new List<HIS_DISEASE_DETAIL_RESULT>();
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

        public HIS_DISEASE_DETAIL_RESULT GetById(long id, HisDiseaseDetailResultSO search)
        {
            HIS_DISEASE_DETAIL_RESULT result = null;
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
