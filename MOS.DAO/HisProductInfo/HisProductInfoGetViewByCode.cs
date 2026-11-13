using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisProductInfo
{
    partial class HisProductInfoGet : EntityBase
    {
        public V_HIS_PRODUCT_INFO GetViewByCode(string code, HisProductInfoSO search)
        {
            V_HIS_PRODUCT_INFO result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_PRODUCT_INFO.AsQueryable().Where(p => p.PRODUCT_INFO_CODE == code);
                        if (search.listVHisProductInfoExpression != null && search.listVHisProductInfoExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisProductInfoExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        result = query.SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
