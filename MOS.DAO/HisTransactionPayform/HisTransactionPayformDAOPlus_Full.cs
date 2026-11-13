using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionPayform
{
    public partial class HisTransactionPayformDAO : EntityBase
    {
        public List<V_HIS_TRANSACTION_PAYFORM> GetView(HisTransactionPayformSO search, CommonParam param)
        {
            List<V_HIS_TRANSACTION_PAYFORM> result = new List<V_HIS_TRANSACTION_PAYFORM>();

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

        public HIS_TRANSACTION_PAYFORM GetByCode(string code, HisTransactionPayformSO search)
        {
            HIS_TRANSACTION_PAYFORM result = null;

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
        
        public V_HIS_TRANSACTION_PAYFORM GetViewById(long id, HisTransactionPayformSO search)
        {
            V_HIS_TRANSACTION_PAYFORM result = null;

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

        public V_HIS_TRANSACTION_PAYFORM GetViewByCode(string code, HisTransactionPayformSO search)
        {
            V_HIS_TRANSACTION_PAYFORM result = null;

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

        public Dictionary<string, HIS_TRANSACTION_PAYFORM> GetDicByCode(HisTransactionPayformSO search, CommonParam param)
        {
            Dictionary<string, HIS_TRANSACTION_PAYFORM> result = new Dictionary<string, HIS_TRANSACTION_PAYFORM>();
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
