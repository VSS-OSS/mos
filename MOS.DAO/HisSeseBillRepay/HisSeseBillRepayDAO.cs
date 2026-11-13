using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSeseBillRepay
{
    public partial class HisSeseBillRepayDAO : EntityBase
    {
        private HisSeseBillRepayCreate CreateWorker
        {
            get
            {
                return (HisSeseBillRepayCreate)Worker.Get<HisSeseBillRepayCreate>();
            }
        }
        private HisSeseBillRepayUpdate UpdateWorker
        {
            get
            {
                return (HisSeseBillRepayUpdate)Worker.Get<HisSeseBillRepayUpdate>();
            }
        }
        private HisSeseBillRepayDelete DeleteWorker
        {
            get
            {
                return (HisSeseBillRepayDelete)Worker.Get<HisSeseBillRepayDelete>();
            }
        }
        private HisSeseBillRepayTruncate TruncateWorker
        {
            get
            {
                return (HisSeseBillRepayTruncate)Worker.Get<HisSeseBillRepayTruncate>();
            }
        }
        private HisSeseBillRepayGet GetWorker
        {
            get
            {
                return (HisSeseBillRepayGet)Worker.Get<HisSeseBillRepayGet>();
            }
        }
        private HisSeseBillRepayCheck CheckWorker
        {
            get
            {
                return (HisSeseBillRepayCheck)Worker.Get<HisSeseBillRepayCheck>();
            }
        }

        public bool Create(HIS_SESE_BILL_REPAY data)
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

        public bool CreateList(List<HIS_SESE_BILL_REPAY> listData)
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

        public bool Update(HIS_SESE_BILL_REPAY data)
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

        public bool UpdateList(List<HIS_SESE_BILL_REPAY> listData)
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

        public bool Delete(HIS_SESE_BILL_REPAY data)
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

        public bool DeleteList(List<HIS_SESE_BILL_REPAY> listData)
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

        public bool Truncate(HIS_SESE_BILL_REPAY data)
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

        public bool TruncateList(List<HIS_SESE_BILL_REPAY> listData)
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

        public List<HIS_SESE_BILL_REPAY> Get(HisSeseBillRepaySO search, CommonParam param)
        {
            List<HIS_SESE_BILL_REPAY> result = new List<HIS_SESE_BILL_REPAY>();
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

        public HIS_SESE_BILL_REPAY GetById(long id, HisSeseBillRepaySO search)
        {
            HIS_SESE_BILL_REPAY result = null;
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
