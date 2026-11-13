using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisCareLevel
{
    partial class HisCareLevelCreate : EntityBase
    {
        public HisCareLevelCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CARE_LEVEL>();
        }

        private BridgeDAO<HIS_CARE_LEVEL> bridgeDAO;

        public bool Create(HIS_CARE_LEVEL data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CARE_LEVEL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
