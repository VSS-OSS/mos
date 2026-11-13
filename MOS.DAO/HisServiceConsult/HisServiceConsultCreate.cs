using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceConsult
{
    partial class HisServiceConsultCreate : EntityBase
    {
        public HisServiceConsultCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_CONSULT>();
        }

        private BridgeDAO<HIS_SERVICE_CONSULT> bridgeDAO;

        public bool Create(HIS_SERVICE_CONSULT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERVICE_CONSULT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
