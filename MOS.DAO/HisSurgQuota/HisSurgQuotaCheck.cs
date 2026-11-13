using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSurgQuota
{
    partial class HisSurgQuotaCheck : EntityBase
    {
        public HisSurgQuotaCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA>();
        }

        private BridgeDAO<HIS_SURG_QUOTA> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
