using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisFundAllocationDt
{
    partial class HisFundAllocationDtUpdate : EntityBase
    {
        public HisFundAllocationDtUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION_DT>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION_DT> bridgeDAO;

        public bool Update(HIS_FUND_ALLOCATION_DT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_FUND_ALLOCATION_DT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
