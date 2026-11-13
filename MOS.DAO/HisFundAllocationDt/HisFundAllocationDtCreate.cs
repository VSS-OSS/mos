using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisFundAllocationDt
{
    partial class HisFundAllocationDtCreate : EntityBase
    {
        public HisFundAllocationDtCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION_DT>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION_DT> bridgeDAO;

        public bool Create(HIS_FUND_ALLOCATION_DT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_FUND_ALLOCATION_DT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
