using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereServDiscount
{
    partial class HisSereServDiscountUpdate : EntityBase
    {
        public HisSereServDiscountUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_DISCOUNT>();
        }

        private BridgeDAO<HIS_SERE_SERV_DISCOUNT> bridgeDAO;

        public bool Update(HIS_SERE_SERV_DISCOUNT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERE_SERV_DISCOUNT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
