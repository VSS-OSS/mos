using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupportRequestFile
{
    partial class HisSupportRequestFileTruncate : EntityBase
    {
        public HisSupportRequestFileTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_FILE>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_FILE> bridgeDAO;

        public bool Truncate(HIS_SUPPORT_REQUEST_FILE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
