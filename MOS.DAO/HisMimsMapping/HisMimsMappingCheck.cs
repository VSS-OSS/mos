using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisMimsMapping
{
    partial class HisMimsMappingCheck : EntityBase
    {
        public HisMimsMappingCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_MAPPING>();
        }

        private BridgeDAO<HIS_MIMS_MAPPING> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
