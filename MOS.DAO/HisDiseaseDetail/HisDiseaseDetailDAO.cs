using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDiseaseDetail
{
    public partial class HisDiseaseDetailDAO : EntityBase
    {
        private HisDiseaseDetailCreate CreateWorker
        {
            get
            {
                return (HisDiseaseDetailCreate)Worker.Get<HisDiseaseDetailCreate>();
            }
        }
        private HisDiseaseDetailUpdate UpdateWorker
        {
            get
            {
                return (HisDiseaseDetailUpdate)Worker.Get<HisDiseaseDetailUpdate>();
            }
        }
        private HisDiseaseDetailDelete DeleteWorker
        {
            get
            {
                return (HisDiseaseDetailDelete)Worker.Get<HisDiseaseDetailDelete>();
            }
        }
        private HisDiseaseDetailTruncate TruncateWorker
        {
            get
            {
                return (HisDiseaseDetailTruncate)Worker.Get<HisDiseaseDetailTruncate>();
            }
        }
        private HisDiseaseDetailGet GetWorker
        {
            get
            {
                return (HisDiseaseDetailGet)Worker.Get<HisDiseaseDetailGet>();
            }
        }
        private HisDiseaseDetailCheck CheckWorker
        {
            get
            {
                return (HisDiseaseDetailCheck)Worker.Get<HisDiseaseDetailCheck>();
            }
        }

        public bool Create(HIS_DISEASE_DETAIL data)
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

        public bool CreateList(List<HIS_DISEASE_DETAIL> listData)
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

        public bool Update(HIS_DISEASE_DETAIL data)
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

        public bool UpdateList(List<HIS_DISEASE_DETAIL> listData)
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

        public bool Delete(HIS_DISEASE_DETAIL data)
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

        public bool DeleteList(List<HIS_DISEASE_DETAIL> listData)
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

        public bool Truncate(HIS_DISEASE_DETAIL data)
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

        public bool TruncateList(List<HIS_DISEASE_DETAIL> listData)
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

        public List<HIS_DISEASE_DETAIL> Get(HisDiseaseDetailSO search, CommonParam param)
        {
            List<HIS_DISEASE_DETAIL> result = new List<HIS_DISEASE_DETAIL>();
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

        public HIS_DISEASE_DETAIL GetById(long id, HisDiseaseDetailSO search)
        {
            HIS_DISEASE_DETAIL result = null;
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
