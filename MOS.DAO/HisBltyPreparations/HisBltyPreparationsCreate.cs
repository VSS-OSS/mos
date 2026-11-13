using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisBltyPreparations
{
    partial class HisBltyPreparationsCreate : EntityBase
    {
        public HisBltyPreparationsCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BLTY_PREPARATIONS>();
        }

        private BridgeDAO<HIS_BLTY_PREPARATIONS> bridgeDAO;

        public bool Create(HIS_BLTY_PREPARATIONS data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_BLTY_PREPARATIONS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
