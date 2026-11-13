using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSereServDiscount
{
    partial class HisSereServDiscountCheck : EntityBase
    {
        public HisSereServDiscountCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_DISCOUNT>();
        }

        private BridgeDAO<HIS_SERE_SERV_DISCOUNT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
