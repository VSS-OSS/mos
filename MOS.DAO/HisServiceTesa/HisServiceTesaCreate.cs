using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceTesa
{
    partial class HisServiceTesaCreate : EntityBase
    {
        public HisServiceTesaCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_TESA>();
        }

        private BridgeDAO<HIS_SERVICE_TESA> bridgeDAO;

        public bool Create(HIS_SERVICE_TESA data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERVICE_TESA> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
