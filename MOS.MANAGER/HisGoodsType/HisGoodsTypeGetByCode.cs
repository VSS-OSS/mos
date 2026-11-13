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
        internal HIS_GOODS_TYPE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisGoodsTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_GOODS_TYPE GetByCode(string code, HisGoodsTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisGoodsTypeDAO.GetByCode(code, filter.Query());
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
