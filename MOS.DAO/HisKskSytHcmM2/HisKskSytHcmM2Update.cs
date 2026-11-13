using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Update : EntityBase
    {
        public HisKskSytHcmM2Update()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM_M2>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM_M2> bridgeDAO;

        public bool Update(HIS_KSK_SYT_HCM_M2 data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_SYT_HCM_M2> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
