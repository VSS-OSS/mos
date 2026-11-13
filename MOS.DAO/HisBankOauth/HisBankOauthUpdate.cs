using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBankOauth
{
    partial class HisBankOauthUpdate : EntityBase
    {
        public HisBankOauthUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BANK_OAUTH>();
        }

        private BridgeDAO<HIS_BANK_OAUTH> bridgeDAO;

        public bool Update(HIS_BANK_OAUTH data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_BANK_OAUTH> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
