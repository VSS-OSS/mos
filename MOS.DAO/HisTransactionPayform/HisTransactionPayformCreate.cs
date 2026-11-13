using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTransactionPayform
{
    partial class HisTransactionPayformCreate : EntityBase
    {
        public HisTransactionPayformCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TRANSACTION_PAYFORM>();
        }

        private BridgeDAO<HIS_TRANSACTION_PAYFORM> bridgeDAO;

        public bool Create(HIS_TRANSACTION_PAYFORM data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TRANSACTION_PAYFORM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
