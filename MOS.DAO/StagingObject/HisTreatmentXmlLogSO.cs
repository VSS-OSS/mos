using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;

namespace MOS.DAO.StagingObject
{
    public class HisTreatmentXmlLogSO : StagingObjectBase
    {
        public List<Expression<Func<HIS_TREATMENT_XML_LOG, bool>>> listHisTreatmentXmlLogExpression = new List<Expression<Func<HIS_TREATMENT_XML_LOG, bool>>>();
    }
}
