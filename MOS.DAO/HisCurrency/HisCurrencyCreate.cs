using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisCurrency
{
    partial class HisCurrencyCreate : EntityBase
    {
        public HisCurrencyCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CURRENCY>();
        }

        private BridgeDAO<HIS_CURRENCY> bridgeDAO;

        public bool Create(HIS_CURRENCY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CURRENCY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
