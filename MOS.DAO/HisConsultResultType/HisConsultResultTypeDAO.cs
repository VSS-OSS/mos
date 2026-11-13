using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultResultType
{
    public partial class HisConsultResultTypeDAO : EntityBase
    {
        private HisConsultResultTypeCreate CreateWorker
        {
            get
            {
                return (HisConsultResultTypeCreate)Worker.Get<HisConsultResultTypeCreate>();
            }
        }
        private HisConsultResultTypeUpdate UpdateWorker
        {
            get
            {
                return (HisConsultResultTypeUpdate)Worker.Get<HisConsultResultTypeUpdate>();
            }
        }
        private HisConsultResultTypeDelete DeleteWorker
        {
            get
            {
                return (HisConsultResultTypeDelete)Worker.Get<HisConsultResultTypeDelete>();
            }
        }
        private HisConsultResultTypeTruncate TruncateWorker
        {
            get
            {
                return (HisConsultResultTypeTruncate)Worker.Get<HisConsultResultTypeTruncate>();
            }
        }
        private HisConsultResultTypeGet GetWorker
        {
            get
            {
                return (HisConsultResultTypeGet)Worker.Get<HisConsultResultTypeGet>();
            }
        }
        private HisConsultResultTypeCheck CheckWorker
        {
            get
            {
                return (HisConsultResultTypeCheck)Worker.Get<HisConsultResultTypeCheck>();
            }
        }

        public bool Create(HIS_CONSULT_RESULT_TYPE data)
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

        public bool CreateList(List<HIS_CONSULT_RESULT_TYPE> listData)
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

        public bool Update(HIS_CONSULT_RESULT_TYPE data)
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

        public bool UpdateList(List<HIS_CONSULT_RESULT_TYPE> listData)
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

        public bool Delete(HIS_CONSULT_RESULT_TYPE data)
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

        public bool DeleteList(List<HIS_CONSULT_RESULT_TYPE> listData)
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

        public bool Truncate(HIS_CONSULT_RESULT_TYPE data)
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

        public bool TruncateList(List<HIS_CONSULT_RESULT_TYPE> listData)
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

        public List<HIS_CONSULT_RESULT_TYPE> Get(HisConsultResultTypeSO search, CommonParam param)
        {
            List<HIS_CONSULT_RESULT_TYPE> result = new List<HIS_CONSULT_RESULT_TYPE>();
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

        public HIS_CONSULT_RESULT_TYPE GetById(long id, HisConsultResultTypeSO search)
        {
            HIS_CONSULT_RESULT_TYPE result = null;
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
