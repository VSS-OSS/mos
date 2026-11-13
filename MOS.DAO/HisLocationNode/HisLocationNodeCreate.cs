using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisLocationNode
{
    partial class HisLocationNodeCreate : EntityBase
    {
        public HisLocationNodeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_LOCATION_NODE>();
        }

        private BridgeDAO<HIS_LOCATION_NODE> bridgeDAO;

        public bool Create(HIS_LOCATION_NODE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_LOCATION_NODE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
