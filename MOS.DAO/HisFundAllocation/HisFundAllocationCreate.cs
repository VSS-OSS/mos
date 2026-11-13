using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisFundAllocation
{
    partial class HisFundAllocationCreate : EntityBase
    {
        public HisFundAllocationCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION> bridgeDAO;

        public bool Create(HIS_FUND_ALLOCATION data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_FUND_ALLOCATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
