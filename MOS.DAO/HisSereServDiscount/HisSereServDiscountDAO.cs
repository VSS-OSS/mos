using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServDiscount
{
    public partial class HisSereServDiscountDAO : EntityBase
    {
        private HisSereServDiscountCreate CreateWorker
        {
            get
            {
                return (HisSereServDiscountCreate)Worker.Get<HisSereServDiscountCreate>();
            }
        }
        private HisSereServDiscountUpdate UpdateWorker
        {
            get
            {
                return (HisSereServDiscountUpdate)Worker.Get<HisSereServDiscountUpdate>();
            }
        }
        private HisSereServDiscountDelete DeleteWorker
        {
            get
            {
                return (HisSereServDiscountDelete)Worker.Get<HisSereServDiscountDelete>();
            }
        }
        private HisSereServDiscountTruncate TruncateWorker
        {
            get
            {
                return (HisSereServDiscountTruncate)Worker.Get<HisSereServDiscountTruncate>();
            }
        }
        private HisSereServDiscountGet GetWorker
        {
            get
            {
                return (HisSereServDiscountGet)Worker.Get<HisSereServDiscountGet>();
            }
        }
        private HisSereServDiscountCheck CheckWorker
        {
            get
            {
                return (HisSereServDiscountCheck)Worker.Get<HisSereServDiscountCheck>();
            }
        }

        public bool Create(HIS_SERE_SERV_DISCOUNT data)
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

        public bool CreateList(List<HIS_SERE_SERV_DISCOUNT> listData)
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

        public bool Update(HIS_SERE_SERV_DISCOUNT data)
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

        public bool UpdateList(List<HIS_SERE_SERV_DISCOUNT> listData)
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

        public bool Delete(HIS_SERE_SERV_DISCOUNT data)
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

        public bool DeleteList(List<HIS_SERE_SERV_DISCOUNT> listData)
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

        public bool Truncate(HIS_SERE_SERV_DISCOUNT data)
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

        public bool TruncateList(List<HIS_SERE_SERV_DISCOUNT> listData)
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

        public List<HIS_SERE_SERV_DISCOUNT> Get(HisSereServDiscountSO search, CommonParam param)
        {
            List<HIS_SERE_SERV_DISCOUNT> result = new List<HIS_SERE_SERV_DISCOUNT>();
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

        public HIS_SERE_SERV_DISCOUNT GetById(long id, HisSereServDiscountSO search)
        {
            HIS_SERE_SERV_DISCOUNT result = null;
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
