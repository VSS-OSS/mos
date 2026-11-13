using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisPatientPackageDtSO : StagingObjectBase
    {
        public HisPatientPackageDtSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_PACKAGE_DT, bool>>> listHisPatientPackageDtExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_PACKAGE_DT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_PACKAGE_DT, bool>>> listVHisPatientPackageDtExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_PACKAGE_DT, bool>>>();
    }
}
