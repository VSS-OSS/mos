using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSurgQuota
{
    partial class HisSurgQuotaUpdate : EntityBase
    {
        public HisSurgQuotaUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA>();
        }

        private BridgeDAO<HIS_SURG_QUOTA> bridgeDAO;

        public bool Update(HIS_SURG_QUOTA data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SURG_QUOTA> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
