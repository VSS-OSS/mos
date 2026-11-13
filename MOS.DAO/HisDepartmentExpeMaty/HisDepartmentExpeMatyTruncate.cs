using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyTruncate : EntityBase
    {
        public HisDepartmentExpeMatyTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DEPARTMENT_EXPE_MATY>();
        }

        private BridgeDAO<HIS_DEPARTMENT_EXPE_MATY> bridgeDAO;

        public bool Truncate(HIS_DEPARTMENT_EXPE_MATY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
