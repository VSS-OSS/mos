using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSupportRequestFile
{
    partial class HisSupportRequestFileUpdate : EntityBase
    {
        public HisSupportRequestFileUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_FILE>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_FILE> bridgeDAO;

        public bool Update(HIS_SUPPORT_REQUEST_FILE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
