using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTransactionPayform
{
    partial class HisTransactionPayformGet : EntityBase
    {
        public HIS_TRANSACTION_PAYFORM GetByCode(string code, HisTransactionPayformSO search)
        {
            HIS_TRANSACTION_PAYFORM result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_TRANSACTION_PAYFORM.AsQueryable().Where(p => p.TRANSACTION_PAYFORM_CODE == code);
                        if (search.listHisTransactionPayformExpression != null && search.listHisTransactionPayformExpression.Count > 0)
                        {
                            foreach (var item in search.listHisTransactionPayformExpression)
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
