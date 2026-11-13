using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyCheck : EntityBase
    {
        public HisDepartmentExpeMatyCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DEPARTMENT_EXPE_MATY>();
        }

        private BridgeDAO<HIS_DEPARTMENT_EXPE_MATY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
