using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskSync
{
    partial class HisKskSyncCreate : EntityBase
    {
        public HisKskSyncCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYNC>();
        }

        private BridgeDAO<HIS_KSK_SYNC> bridgeDAO;

        public bool Create(HIS_KSK_SYNC data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_SYNC> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
