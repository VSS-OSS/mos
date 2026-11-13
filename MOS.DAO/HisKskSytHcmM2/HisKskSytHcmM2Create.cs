using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Create : EntityBase
    {
        public HisKskSytHcmM2Create()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM_M2>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM_M2> bridgeDAO;

        public bool Create(HIS_KSK_SYT_HCM_M2 data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_SYT_HCM_M2> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
