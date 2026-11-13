using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisPayFormBankFeeSO : StagingObjectBase
    {
        public HisPayFormBankFeeSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PAY_FORM_BANK_FEE, bool>>> listHisPayFormBankFeeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PAY_FORM_BANK_FEE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_PAY_FORM_BANK_FEE, bool>>> listVHisPayFormBankFeeExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_PAY_FORM_BANK_FEE, bool>>>();
    }
}
