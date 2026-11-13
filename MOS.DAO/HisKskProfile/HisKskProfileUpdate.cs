using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskProfile
{
    partial class HisKskProfileUpdate : EntityBase
    {
        public HisKskProfileUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_PROFILE>();
        }

        private BridgeDAO<HIS_KSK_PROFILE> bridgeDAO;

        public bool Update(HIS_KSK_PROFILE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_PROFILE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
