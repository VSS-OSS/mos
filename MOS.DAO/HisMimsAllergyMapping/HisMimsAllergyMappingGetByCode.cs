using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingGet : EntityBase
    {
        public HIS_MIMS_ALLERGY_MAPPING GetByCode(string code, HisMimsAllergyMappingSO search)
        {
            HIS_MIMS_ALLERGY_MAPPING result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_MIMS_ALLERGY_MAPPING.AsQueryable().Where(p => p.MIMS_ALLERGY_MAPPING_CODE == code);
                        if (search.listHisMimsAllergyMappingExpression != null && search.listHisMimsAllergyMappingExpression.Count > 0)
                        {
                            foreach (var item in search.listHisMimsAllergyMappingExpression)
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
