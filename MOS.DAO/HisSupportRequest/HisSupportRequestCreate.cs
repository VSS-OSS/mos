using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSupportRequest
{
    partial class HisSupportRequestCreate : EntityBase
    {
        public HisSupportRequestCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST> bridgeDAO;

        public bool Create(HIS_SUPPORT_REQUEST data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SUPPORT_REQUEST> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
