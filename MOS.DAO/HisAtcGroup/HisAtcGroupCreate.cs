using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisAtcGroup
{
    partial class HisAtcGroupCreate : EntityBase
    {
        public HisAtcGroupCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ATC_GROUP>();
        }

        private BridgeDAO<HIS_ATC_GROUP> bridgeDAO;

        public bool Create(HIS_ATC_GROUP data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_ATC_GROUP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
