using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCurrency
{
    partial class HisCurrencyUpdate : EntityBase
    {
        public HisCurrencyUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CURRENCY>();
        }

        private BridgeDAO<HIS_CURRENCY> bridgeDAO;

        public bool Update(HIS_CURRENCY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CURRENCY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
