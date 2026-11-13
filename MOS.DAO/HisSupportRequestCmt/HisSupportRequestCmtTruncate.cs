using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtTruncate : EntityBase
    {
        public HisSupportRequestCmtTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_CMT>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_CMT> bridgeDAO;

        public bool Truncate(HIS_SUPPORT_REQUEST_CMT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
