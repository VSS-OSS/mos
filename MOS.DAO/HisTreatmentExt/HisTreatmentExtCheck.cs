using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTreatmentExt
{
    partial class HisTreatmentExtCheck : EntityBase
    {
        public HisTreatmentExtCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_EXT>();
        }

        private BridgeDAO<HIS_TREATMENT_EXT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
