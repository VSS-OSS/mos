using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsMapping
{
    partial class HisMimsMappingGet : EntityBase
    {
        public HIS_MIMS_MAPPING GetByCode(string code, HisMimsMappingSO search)
        {
            HIS_MIMS_MAPPING result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_MIMS_MAPPING.AsQueryable().Where(p => p.MIMS_MAPPING_CODE == code);
                        if (search.listHisMimsMappingExpression != null && search.listHisMimsMappingExpression.Count > 0)
                        {
                            foreach (var item in search.listHisMimsMappingExpression)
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
