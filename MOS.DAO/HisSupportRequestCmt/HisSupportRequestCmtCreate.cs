using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtCreate : EntityBase
    {
        public HisSupportRequestCmtCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_CMT>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_CMT> bridgeDAO;

        public bool Create(HIS_SUPPORT_REQUEST_CMT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SUPPORT_REQUEST_CMT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
