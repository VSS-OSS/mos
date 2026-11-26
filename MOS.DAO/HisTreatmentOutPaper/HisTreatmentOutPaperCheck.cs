using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperCheck : EntityBase
    {
        public HisTreatmentOutPaperCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_OUT_PAPER>();
        }

        private BridgeDAO<HIS_TREATMENT_OUT_PAPER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
