using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTreatmentXmlLogSO : StagingObjectBase
    {
        public HisTreatmentXmlLogSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML_LOG, bool>>> listHisTreatmentXmlLogExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML_LOG, bool>>>();
    }
}
