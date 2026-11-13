using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyGet : EntityBase
    {
        public HIS_ANCILLARY_SERV_PATY GetByCode(string code, HisAncillaryServPatySO search)
        {
            HIS_ANCILLARY_SERV_PATY result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_ANCILLARY_SERV_PATY.AsQueryable().Where(p => p.ANCILLARY_SERV_PATY_CODE == code);
                        if (search.listHisAncillaryServPatyExpression != null && search.listHisAncillaryServPatyExpression.Count > 0)
                        {
                            foreach (var item in search.listHisAncillaryServPatyExpression)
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
