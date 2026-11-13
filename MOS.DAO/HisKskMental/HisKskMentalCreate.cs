using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskMental
{
    partial class HisKskMentalCreate : EntityBase
    {
        public HisKskMentalCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_MENTAL>();
        }

        private BridgeDAO<HIS_KSK_MENTAL> bridgeDAO;

        public bool Create(HIS_KSK_MENTAL data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_MENTAL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
