using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisGoodsType
{
    partial class HisGoodsTypeCheck : EntityBase
    {
        public HisGoodsTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GOODS_TYPE>();
        }

        private BridgeDAO<HIS_GOODS_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
