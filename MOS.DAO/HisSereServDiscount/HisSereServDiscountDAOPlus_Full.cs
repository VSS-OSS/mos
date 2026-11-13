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

        public HIS_SERE_SERV_DISCOUNT GetByCode(string code, HisSereServDiscountSO search)
        {
            HIS_SERE_SERV_DISCOUNT result = null;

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

        public V_HIS_SERE_SERV_DISCOUNT GetViewByCode(string code, HisSereServDiscountSO search)
        {
            V_HIS_SERE_SERV_DISCOUNT result = null;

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

        public Dictionary<string, HIS_SERE_SERV_DISCOUNT> GetDicByCode(HisSereServDiscountSO search, CommonParam param)
        {
            Dictionary<string, HIS_SERE_SERV_DISCOUNT> result = new Dictionary<string, HIS_SERE_SERV_DISCOUNT>();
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
