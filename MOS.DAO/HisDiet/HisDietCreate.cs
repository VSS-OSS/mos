using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisDiet
{
    partial class HisDietCreate : EntityBase
    {
        public HisDietCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DIET>();
        }

        private BridgeDAO<HIS_DIET> bridgeDAO;

        public bool Create(HIS_DIET data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_DIET> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
