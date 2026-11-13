using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyCheck : EntityBase
    {
        public HisIcdSkinPathologyCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ICD_SKIN_PATHOLOGY>();
        }

        private BridgeDAO<HIS_ICD_SKIN_PATHOLOGY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
