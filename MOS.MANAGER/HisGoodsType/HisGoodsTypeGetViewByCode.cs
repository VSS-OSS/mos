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
        internal V_HIS_GOODS_TYPE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisGoodsTypeViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_GOODS_TYPE GetViewByCode(string code, HisGoodsTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisGoodsTypeDAO.GetViewByCode(code, filter.Query());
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
