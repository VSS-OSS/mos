using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisPatientPackageSO : StagingObjectBase
    {
        public HisPatientPackageSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_PACKAGE, bool>>> listHisPatientPackageExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_PACKAGE, bool>>>();
    }
}
