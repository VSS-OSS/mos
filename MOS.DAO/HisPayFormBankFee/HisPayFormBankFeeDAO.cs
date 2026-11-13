using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPayFormBankFee
{
    public partial class HisPayFormBankFeeDAO : EntityBase
    {
        private HisPayFormBankFeeCreate CreateWorker
        {
            get
            {
                return (HisPayFormBankFeeCreate)Worker.Get<HisPayFormBankFeeCreate>();
            }
        }
        private HisPayFormBankFeeUpdate UpdateWorker
        {
            get
            {
                return (HisPayFormBankFeeUpdate)Worker.Get<HisPayFormBankFeeUpdate>();
            }
        }
        private HisPayFormBankFeeDelete DeleteWorker
        {
            get
            {
                return (HisPayFormBankFeeDelete)Worker.Get<HisPayFormBankFeeDelete>();
            }
        }
        private HisPayFormBankFeeTruncate TruncateWorker
        {
            get
            {
                return (HisPayFormBankFeeTruncate)Worker.Get<HisPayFormBankFeeTruncate>();
            }
        }
        private HisPayFormBankFeeGet GetWorker
        {
            get
            {
                return (HisPayFormBankFeeGet)Worker.Get<HisPayFormBankFeeGet>();
            }
        }
        private HisPayFormBankFeeCheck CheckWorker
        {
            get
            {
                return (HisPayFormBankFeeCheck)Worker.Get<HisPayFormBankFeeCheck>();
            }
        }

        public bool Create(HIS_PAY_FORM_BANK_FEE data)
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

        public bool CreateList(List<HIS_PAY_FORM_BANK_FEE> listData)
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

        public bool Update(HIS_PAY_FORM_BANK_FEE data)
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

        public bool UpdateList(List<HIS_PAY_FORM_BANK_FEE> listData)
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

        public bool Delete(HIS_PAY_FORM_BANK_FEE data)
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

        public bool DeleteList(List<HIS_PAY_FORM_BANK_FEE> listData)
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

        public bool Truncate(HIS_PAY_FORM_BANK_FEE data)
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

        public bool TruncateList(List<HIS_PAY_FORM_BANK_FEE> listData)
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

        public List<HIS_PAY_FORM_BANK_FEE> Get(HisPayFormBankFeeSO search, CommonParam param)
        {
            List<HIS_PAY_FORM_BANK_FEE> result = new List<HIS_PAY_FORM_BANK_FEE>();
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

        public HIS_PAY_FORM_BANK_FEE GetById(long id, HisPayFormBankFeeSO search)
        {
            HIS_PAY_FORM_BANK_FEE result = null;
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
