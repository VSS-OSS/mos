using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceConsult
{
    partial class HisServiceConsultUpdate : EntityBase
    {
        public HisServiceConsultUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_CONSULT>();
        }

        private BridgeDAO<HIS_SERVICE_CONSULT> bridgeDAO;

        public bool Update(HIS_SERVICE_CONSULT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERVICE_CONSULT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
