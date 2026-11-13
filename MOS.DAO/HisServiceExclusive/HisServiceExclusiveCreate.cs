using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceExclusive
{
    partial class HisServiceExclusiveCreate : EntityBase
    {
        public HisServiceExclusiveCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_EXCLUSIVE>();
        }

        private BridgeDAO<HIS_SERVICE_EXCLUSIVE> bridgeDAO;

        public bool Create(HIS_SERVICE_EXCLUSIVE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
