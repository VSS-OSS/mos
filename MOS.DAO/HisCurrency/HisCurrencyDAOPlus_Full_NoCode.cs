using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisCurrency
{
    public partial class HisCurrencyDAO : EntityBase
    {
        public List<V_HIS_CURRENCY> GetView(HisCurrencySO search, CommonParam param)
        {
            List<V_HIS_CURRENCY> result = new List<V_HIS_CURRENCY>();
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

        public V_HIS_CURRENCY GetViewById(long id, HisCurrencySO search)
        {
            V_HIS_CURRENCY result = null;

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
    }
}
