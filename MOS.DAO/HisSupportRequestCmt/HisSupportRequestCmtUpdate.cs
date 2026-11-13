using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtUpdate : EntityBase
    {
        public HisSupportRequestCmtUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_CMT>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_CMT> bridgeDAO;

        public bool Update(HIS_SUPPORT_REQUEST_CMT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
