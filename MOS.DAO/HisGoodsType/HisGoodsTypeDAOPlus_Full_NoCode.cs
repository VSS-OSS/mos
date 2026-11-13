using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisGoodsType
{
    public partial class HisGoodsTypeDAO : EntityBase
    {
        public List<V_HIS_GOODS_TYPE> GetView(HisGoodsTypeSO search, CommonParam param)
        {
            List<V_HIS_GOODS_TYPE> result = new List<V_HIS_GOODS_TYPE>();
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

        public V_HIS_GOODS_TYPE GetViewById(long id, HisGoodsTypeSO search)
        {
            V_HIS_GOODS_TYPE result = null;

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
