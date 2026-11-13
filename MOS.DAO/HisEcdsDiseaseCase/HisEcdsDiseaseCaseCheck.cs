using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseCheck : EntityBase
    {
        public HisEcdsDiseaseCaseCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ECDS_DISEASE_CASE>();
        }

        private BridgeDAO<HIS_ECDS_DISEASE_CASE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
