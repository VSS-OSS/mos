using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisCareerTitle
{
    public partial class HisCareerTitleDAO : EntityBase
    {
        private HisCareerTitleCreate CreateWorker
        {
            get
            {
                return (HisCareerTitleCreate)Worker.Get<HisCareerTitleCreate>();
            }
        }
        private HisCareerTitleUpdate UpdateWorker
        {
            get
            {
                return (HisCareerTitleUpdate)Worker.Get<HisCareerTitleUpdate>();
            }
        }
        private HisCareerTitleDelete DeleteWorker
        {
            get
            {
                return (HisCareerTitleDelete)Worker.Get<HisCareerTitleDelete>();
            }
        }
        private HisCareerTitleTruncate TruncateWorker
        {
            get
            {
                return (HisCareerTitleTruncate)Worker.Get<HisCareerTitleTruncate>();
            }
        }
        private HisCareerTitleGet GetWorker
        {
            get
            {
                return (HisCareerTitleGet)Worker.Get<HisCareerTitleGet>();
            }
        }
        private HisCareerTitleCheck CheckWorker
        {
            get
            {
                return (HisCareerTitleCheck)Worker.Get<HisCareerTitleCheck>();
            }
        }

        public bool Create(HIS_CAREER_TITLE data)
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

        public bool CreateList(List<HIS_CAREER_TITLE> listData)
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

        public bool Update(HIS_CAREER_TITLE data)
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

        public bool UpdateList(List<HIS_CAREER_TITLE> listData)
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

        public bool Delete(HIS_CAREER_TITLE data)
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

        public bool DeleteList(List<HIS_CAREER_TITLE> listData)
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

        public bool Truncate(HIS_CAREER_TITLE data)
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

        public bool TruncateList(List<HIS_CAREER_TITLE> listData)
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

        public List<HIS_CAREER_TITLE> Get(HisCareerTitleSO search, CommonParam param)
        {
            List<HIS_CAREER_TITLE> result = new List<HIS_CAREER_TITLE>();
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

        public HIS_CAREER_TITLE GetById(long id, HisCareerTitleSO search)
        {
            HIS_CAREER_TITLE result = null;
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
