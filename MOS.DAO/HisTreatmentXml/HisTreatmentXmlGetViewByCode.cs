using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTreatmentXml
{
    partial class HisTreatmentXmlGet : EntityBase
    {
        public V_HIS_TREATMENT_XML GetViewByCode(string code, HisTreatmentXmlSO search)
        {
            V_HIS_TREATMENT_XML result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_TREATMENT_XML.AsQueryable().Where(p => p.TREATMENT_XML_CODE == code);
                        if (search.listVHisTreatmentXmlExpression != null && search.listVHisTreatmentXmlExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisTreatmentXmlExpression)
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
