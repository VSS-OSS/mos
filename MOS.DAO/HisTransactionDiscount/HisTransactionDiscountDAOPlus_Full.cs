using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionDiscount
{
    public partial class HisTransactionDiscountDAO : EntityBase
    {
        public List<V_HIS_TRANSACTION_DISCOUNT> GetView(HisTransactionDiscountSO search, CommonParam param)
        {
            List<V_HIS_TRANSACTION_DISCOUNT> result = new List<V_HIS_TRANSACTION_DISCOUNT>();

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

        public HIS_TRANSACTION_DISCOUNT GetByCode(string code, HisTransactionDiscountSO search)
        {
            HIS_TRANSACTION_DISCOUNT result = null;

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
        
        public V_HIS_TRANSACTION_DISCOUNT GetViewById(long id, HisTransactionDiscountSO search)
        {
            V_HIS_TRANSACTION_DISCOUNT result = null;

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

        public V_HIS_TRANSACTION_DISCOUNT GetViewByCode(string code, HisTransactionDiscountSO search)
        {
            V_HIS_TRANSACTION_DISCOUNT result = null;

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

        public Dictionary<string, HIS_TRANSACTION_DISCOUNT> GetDicByCode(HisTransactionDiscountSO search, CommonParam param)
        {
            Dictionary<string, HIS_TRANSACTION_DISCOUNT> result = new Dictionary<string, HIS_TRANSACTION_DISCOUNT>();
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
