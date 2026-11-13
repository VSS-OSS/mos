using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisProductInfo
{
    public partial class HisProductInfoDAO : EntityBase
    {
        public List<V_HIS_PRODUCT_INFO> GetView(HisProductInfoSO search, CommonParam param)
        {
            List<V_HIS_PRODUCT_INFO> result = new List<V_HIS_PRODUCT_INFO>();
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

        public V_HIS_PRODUCT_INFO GetViewById(long id, HisProductInfoSO search)
        {
            V_HIS_PRODUCT_INFO result = null;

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
