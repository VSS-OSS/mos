using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyUpdate : EntityBase
    {
        public HisAncillaryServPatyUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ANCILLARY_SERV_PATY>();
        }

        private BridgeDAO<HIS_ANCILLARY_SERV_PATY> bridgeDAO;

        public bool Update(HIS_ANCILLARY_SERV_PATY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_ANCILLARY_SERV_PATY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
