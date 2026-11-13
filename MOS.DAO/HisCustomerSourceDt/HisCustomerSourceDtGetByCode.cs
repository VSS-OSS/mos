using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtGet : EntityBase
    {
        public HIS_CUSTOMER_SOURCE_DT GetByCode(string code, HisCustomerSourceDtSO search)
        {
            HIS_CUSTOMER_SOURCE_DT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_CUSTOMER_SOURCE_DT.AsQueryable().Where(p => p.CUSTOMER_SOURCE_DT_CODE == code);
                        if (search.listHisCustomerSourceDtExpression != null && search.listHisCustomerSourceDtExpression.Count > 0)
                        {
                            foreach (var item in search.listHisCustomerSourceDtExpression)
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
