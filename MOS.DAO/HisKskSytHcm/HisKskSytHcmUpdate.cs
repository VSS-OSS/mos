using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSytHcm
{
    partial class HisKskSytHcmUpdate : EntityBase
    {
        public HisKskSytHcmUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM> bridgeDAO;

        public bool Update(HIS_KSK_SYT_HCM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_SYT_HCM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
