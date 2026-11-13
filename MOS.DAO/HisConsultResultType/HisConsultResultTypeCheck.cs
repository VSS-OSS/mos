using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisConsultResultType
{
    partial class HisConsultResultTypeCheck : EntityBase
    {
        public HisConsultResultTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_RESULT_TYPE>();
        }

        private BridgeDAO<HIS_CONSULT_RESULT_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
