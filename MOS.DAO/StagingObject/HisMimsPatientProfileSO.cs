using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisMimsPatientProfileSO : StagingObjectBase
    {
        public HisMimsPatientProfileSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<HIS_MIMS_PATIENT_PROFILE, bool>>> listHisMimsPatientProfileExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MIMS_PATIENT_PROFILE, bool>>>();
    }
}
