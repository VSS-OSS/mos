using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServDiscount
{
    public partial class HisSereServDiscountDAO : EntityBase
    {
        public List<V_HIS_SERE_SERV_DISCOUNT> GetView(HisSereServDiscountSO search, CommonParam param)
        {
            List<V_HIS_SERE_SERV_DISCOUNT> result = new List<V_HIS_SERE_SERV_DISCOUNT>();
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

        public V_HIS_SERE_SERV_DISCOUNT GetViewById(long id, HisSereServDiscountSO search)
        {
            V_HIS_SERE_SERV_DISCOUNT result = null;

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
