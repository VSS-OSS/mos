using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskUnderSix
{
    partial class HisKskUnderSixGet : EntityBase
    {
        public HIS_KSK_UNDER_SIX GetByCode(string code, HisKskUnderSixSO search)
        {
            HIS_KSK_UNDER_SIX result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_KSK_UNDER_SIX.AsQueryable().Where(p => p.KSK_UNDER_SIX_CODE == code);
                        if (search.listHisKskUnderSixExpression != null && search.listHisKskUnderSixExpression.Count > 0)
                        {
                            foreach (var item in search.listHisKskUnderSixExpression)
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
