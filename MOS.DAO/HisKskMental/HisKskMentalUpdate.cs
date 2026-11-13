using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskMental
{
    partial class HisKskMentalUpdate : EntityBase
    {
        public HisKskMentalUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_MENTAL>();
        }

        private BridgeDAO<HIS_KSK_MENTAL> bridgeDAO;

        public bool Update(HIS_KSK_MENTAL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_MENTAL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
