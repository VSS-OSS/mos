using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSeseBillRepay
{
    partial class HisSeseBillRepayCreate : EntityBase
    {
        public HisSeseBillRepayCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SESE_BILL_REPAY>();
        }

        private BridgeDAO<HIS_SESE_BILL_REPAY> bridgeDAO;

        public bool Create(HIS_SESE_BILL_REPAY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SESE_BILL_REPAY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
