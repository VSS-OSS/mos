using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisGoodsType
{
    partial class HisGoodsTypeUpdate : EntityBase
    {
        public HisGoodsTypeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GOODS_TYPE>();
        }

        private BridgeDAO<HIS_GOODS_TYPE> bridgeDAO;

        public bool Update(HIS_GOODS_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_GOODS_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
