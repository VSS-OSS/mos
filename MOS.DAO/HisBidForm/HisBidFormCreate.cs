using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisBidForm
{
    partial class HisBidFormCreate : EntityBase
    {
        public HisBidFormCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_FORM>();
        }

        private BridgeDAO<HIS_BID_FORM> bridgeDAO;

        public bool Create(HIS_BID_FORM data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_BID_FORM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
