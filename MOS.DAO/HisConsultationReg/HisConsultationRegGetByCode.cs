using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisConsultationReg
{
    partial class HisConsultationRegGet : EntityBase
    {
        public HIS_CONSULTATION_REG GetByCode(string code, HisConsultationRegSO search)
        {
            HIS_CONSULTATION_REG result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_CONSULTATION_REG.AsQueryable().Where(p => p.CONSULTATION_REG_CODE == code);
                        if (search.listHisConsultationRegExpression != null && search.listHisConsultationRegExpression.Count > 0)
                        {
                            foreach (var item in search.listHisConsultationRegExpression)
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
