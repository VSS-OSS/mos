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
        public HIS_PAY_FORM_BANK_FEE GetByCode(string code, HisPayFormBankFeeSO search)
        {
            HIS_PAY_FORM_BANK_FEE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_PAY_FORM_BANK_FEE.AsQueryable().Where(p => p.PAY_FORM_BANK_FEE_CODE == code);
                        if (search.listHisPayFormBankFeeExpression != null && search.listHisPayFormBankFeeExpression.Count > 0)
                        {
                            foreach (var item in search.listHisPayFormBankFeeExpression)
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
