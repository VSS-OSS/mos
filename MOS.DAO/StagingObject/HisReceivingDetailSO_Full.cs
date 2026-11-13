using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisReceivingDetailSO : StagingObjectBase
    {
        public HisReceivingDetailSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_RECEIVING_DETAIL, bool>>> listHisReceivingDetailExpression = new List<System.Linq.Expressions.Expression<Func<HIS_RECEIVING_DETAIL, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_RECEIVING_DETAIL, bool>>> listVHisReceivingDetailExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_RECEIVING_DETAIL, bool>>>();
    }
}
