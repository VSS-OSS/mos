using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSeseBillRepay
{
    partial class HisSeseBillRepayCheck : EntityBase
    {
        public HisSeseBillRepayCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SESE_BILL_REPAY>();
        }

        private BridgeDAO<HIS_SESE_BILL_REPAY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
