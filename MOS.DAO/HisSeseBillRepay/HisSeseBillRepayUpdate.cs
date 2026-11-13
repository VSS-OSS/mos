using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSeseBillRepay
{
    partial class HisSeseBillRepayUpdate : EntityBase
    {
        public HisSeseBillRepayUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SESE_BILL_REPAY>();
        }

        private BridgeDAO<HIS_SESE_BILL_REPAY> bridgeDAO;

        public bool Update(HIS_SESE_BILL_REPAY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SESE_BILL_REPAY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
