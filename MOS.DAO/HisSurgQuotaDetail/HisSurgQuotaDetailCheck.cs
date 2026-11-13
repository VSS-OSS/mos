using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailCheck : EntityBase
    {
        public HisSurgQuotaDetailCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA_DETAIL>();
        }

        private BridgeDAO<HIS_SURG_QUOTA_DETAIL> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
