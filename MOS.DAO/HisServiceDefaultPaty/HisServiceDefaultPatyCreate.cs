using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyCreate : EntityBase
    {
        public HisServiceDefaultPatyCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_DEFAULT_PATY>();
        }

        private BridgeDAO<HIS_SERVICE_DEFAULT_PATY> bridgeDAO;

        public bool Create(HIS_SERVICE_DEFAULT_PATY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
