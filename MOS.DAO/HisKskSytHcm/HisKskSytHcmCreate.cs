using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskSytHcm
{
    partial class HisKskSytHcmCreate : EntityBase
    {
        public HisKskSytHcmCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM> bridgeDAO;

        public bool Create(HIS_KSK_SYT_HCM data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_SYT_HCM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
