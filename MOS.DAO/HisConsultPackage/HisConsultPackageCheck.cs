using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisConsultPackage
{
    partial class HisConsultPackageCheck : EntityBase
    {
        public HisConsultPackageCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_PACKAGE>();
        }

        private BridgeDAO<HIS_CONSULT_PACKAGE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
