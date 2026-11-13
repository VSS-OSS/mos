using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyCreate : EntityBase
    {
        public HisAncillaryServPatyCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ANCILLARY_SERV_PATY>();
        }

        private BridgeDAO<HIS_ANCILLARY_SERV_PATY> bridgeDAO;

        public bool Create(HIS_ANCILLARY_SERV_PATY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_ANCILLARY_SERV_PATY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
