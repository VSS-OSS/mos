using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetail
{
    partial class HisDiseaseDetailCheck : EntityBase
    {
        public HisDiseaseDetailCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
