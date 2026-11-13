using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServDiscount
{
    partial class HisSereServDiscountCreate : EntityBase
    {
        public HisSereServDiscountCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_DISCOUNT>();
        }

        private BridgeDAO<HIS_SERE_SERV_DISCOUNT> bridgeDAO;

        public bool Create(HIS_SERE_SERV_DISCOUNT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERE_SERV_DISCOUNT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
