using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPayFormBankFee
{
    partial class HisPayFormBankFeeGet : EntityBase
    {
        public V_HIS_PAY_FORM_BANK_FEE GetViewByCode(string code, HisPayFormBankFeeSO search)
        {
            V_HIS_PAY_FORM_BANK_FEE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_PAY_FORM_BANK_FEE.AsQueryable().Where(p => p.PAY_FORM_BANK_FEE_CODE == code);
                        if (search.listVHisPayFormBankFeeExpression != null && search.listVHisPayFormBankFeeExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisPayFormBankFeeExpression)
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
