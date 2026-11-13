using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskProDriver
{
    partial class HisKskProDriverCreate : EntityBase
    {
        public HisKskProDriverCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_PRO_DRIVER>();
        }

        private BridgeDAO<HIS_KSK_PRO_DRIVER> bridgeDAO;

        public bool Create(HIS_KSK_PRO_DRIVER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_PRO_DRIVER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
