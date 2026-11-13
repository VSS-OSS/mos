using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupportRequest
{
    partial class HisSupportRequestUpdate : EntityBase
    {
        public HisSupportRequestUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST> bridgeDAO;

        public bool Update(HIS_SUPPORT_REQUEST data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SUPPORT_REQUEST> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
