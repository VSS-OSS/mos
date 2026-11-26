using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTreatmentOutPaperSO : StagingObjectBase
    {
        public HisTreatmentOutPaperSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_OUT_PAPER, bool>>> listHisTreatmentOutPaperExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_OUT_PAPER, bool>>>();
    }
}
