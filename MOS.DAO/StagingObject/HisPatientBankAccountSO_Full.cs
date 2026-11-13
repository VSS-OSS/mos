using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisPatientBankAccountSO : StagingObjectBase
    {
        public HisPatientBankAccountSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_BANK_ACCOUNT, bool>>> listHisPatientBankAccountExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PATIENT_BANK_ACCOUNT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_BANK_ACCOUNT, bool>>> listVHisPatientBankAccountExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PATIENT_BANK_ACCOUNT, bool>>>();
    }
}
