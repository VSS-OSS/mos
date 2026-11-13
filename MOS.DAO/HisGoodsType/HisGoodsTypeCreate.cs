using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisGoodsType
{
    partial class HisGoodsTypeCreate : EntityBase
    {
        public HisGoodsTypeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_GOODS_TYPE>();
        }

        private BridgeDAO<HIS_GOODS_TYPE> bridgeDAO;

        public bool Create(HIS_GOODS_TYPE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_GOODS_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
