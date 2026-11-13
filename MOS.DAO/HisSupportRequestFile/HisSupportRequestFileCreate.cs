using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSupportRequestFile
{
    partial class HisSupportRequestFileCreate : EntityBase
    {
        public HisSupportRequestFileCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SUPPORT_REQUEST_FILE>();
        }

        private BridgeDAO<HIS_SUPPORT_REQUEST_FILE> bridgeDAO;

        public bool Create(HIS_SUPPORT_REQUEST_FILE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
