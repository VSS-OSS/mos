using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtUpdate : EntityBase
    {
        public HisCustomerSourceDtUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE_DT>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE_DT> bridgeDAO;

        public bool Update(HIS_CUSTOMER_SOURCE_DT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
