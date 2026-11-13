using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPayFormBankFee
{
    public partial class HisPayFormBankFeeDAO : EntityBase
    {
        public List<V_HIS_PAY_FORM_BANK_FEE> GetView(HisPayFormBankFeeSO search, CommonParam param)
        {
            List<V_HIS_PAY_FORM_BANK_FEE> result = new List<V_HIS_PAY_FORM_BANK_FEE>();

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

        public HIS_PAY_FORM_BANK_FEE GetByCode(string code, HisPayFormBankFeeSO search)
        {
            HIS_PAY_FORM_BANK_FEE result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
        
        public V_HIS_PAY_FORM_BANK_FEE GetViewById(long id, HisPayFormBankFeeSO search)
        {
            V_HIS_PAY_FORM_BANK_FEE result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public V_HIS_PAY_FORM_BANK_FEE GetViewByCode(string code, HisPayFormBankFeeSO search)
        {
            V_HIS_PAY_FORM_BANK_FEE result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public Dictionary<string, HIS_PAY_FORM_BANK_FEE> GetDicByCode(HisPayFormBankFeeSO search, CommonParam param)
        {
            Dictionary<string, HIS_PAY_FORM_BANK_FEE> result = new Dictionary<string, HIS_PAY_FORM_BANK_FEE>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {
            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
