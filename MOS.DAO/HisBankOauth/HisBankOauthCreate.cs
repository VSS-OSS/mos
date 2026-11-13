using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisBankOauth
{
    partial class HisBankOauthCreate : EntityBase
    {
        public HisBankOauthCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BANK_OAUTH>();
        }

        private BridgeDAO<HIS_BANK_OAUTH> bridgeDAO;

        public bool Create(HIS_BANK_OAUTH data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_BANK_OAUTH> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
