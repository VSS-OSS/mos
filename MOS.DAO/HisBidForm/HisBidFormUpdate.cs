using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidForm
{
    partial class HisBidFormUpdate : EntityBase
    {
        public HisBidFormUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_FORM>();
        }

        private BridgeDAO<HIS_BID_FORM> bridgeDAO;

        public bool Update(HIS_BID_FORM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_BID_FORM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
