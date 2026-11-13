using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPatientBankAccount
{
    partial class HisPatientBankAccountGet : EntityBase
    {
        public V_HIS_PATIENT_BANK_ACCOUNT GetViewByCode(string code, HisPatientBankAccountSO search)
        {
            V_HIS_PATIENT_BANK_ACCOUNT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_PATIENT_BANK_ACCOUNT.AsQueryable().Where(p => p.PATIENT_BANK_ACCOUNT_CODE == code);
                        if (search.listVHisPatientBankAccountExpression != null && search.listVHisPatientBankAccountExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisPatientBankAccountExpression)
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
