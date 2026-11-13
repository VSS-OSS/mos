using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtCreate : EntityBase
    {
        public HisCustomerSourceDtCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CUSTOMER_SOURCE_DT>();
        }

        private BridgeDAO<HIS_CUSTOMER_SOURCE_DT> bridgeDAO;

        public bool Create(HIS_CUSTOMER_SOURCE_DT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
