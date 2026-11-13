using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyUpdate : EntityBase
    {
        public HisServiceDefaultPatyUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_DEFAULT_PATY>();
        }

        private BridgeDAO<HIS_SERVICE_DEFAULT_PATY> bridgeDAO;

        public bool Update(HIS_SERVICE_DEFAULT_PATY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
