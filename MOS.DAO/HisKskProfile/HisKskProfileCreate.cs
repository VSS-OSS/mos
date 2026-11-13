using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskProfile
{
    partial class HisKskProfileCreate : EntityBase
    {
        public HisKskProfileCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_PROFILE>();
        }

        private BridgeDAO<HIS_KSK_PROFILE> bridgeDAO;

        public bool Create(HIS_KSK_PROFILE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_PROFILE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
