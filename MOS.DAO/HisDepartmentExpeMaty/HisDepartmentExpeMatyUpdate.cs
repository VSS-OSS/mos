using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyUpdate : EntityBase
    {
        public HisDepartmentExpeMatyUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DEPARTMENT_EXPE_MATY>();
        }

        private BridgeDAO<HIS_DEPARTMENT_EXPE_MATY> bridgeDAO;

        public bool Update(HIS_DEPARTMENT_EXPE_MATY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
