using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisGoodsType
{
    partial class HisGoodsTypeGet : BusinessBase
    {
        internal HisGoodsTypeGet()
            : base()
        {

        }

        internal HisGoodsTypeGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_GOODS_TYPE> Get(HisGoodsTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisGoodsTypeDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_GOODS_TYPE GetById(long id)
        {
            try
            {
                return GetById(id, new HisGoodsTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_GOODS_TYPE GetById(long id, HisGoodsTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisGoodsTypeDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
