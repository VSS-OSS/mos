using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultCheck : EntityBase
    {
        public HisDiseaseDetailResultCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL_RESULT>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL_RESULT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
