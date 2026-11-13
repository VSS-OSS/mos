using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskUnderSix
{
    partial class HisKskUnderSixCreate : EntityBase
    {
        public HisKskUnderSixCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_UNDER_SIX>();
        }

        private BridgeDAO<HIS_KSK_UNDER_SIX> bridgeDAO;

        public bool Create(HIS_KSK_UNDER_SIX data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_UNDER_SIX> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
