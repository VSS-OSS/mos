using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyCreate : EntityBase
    {
        public HisDepartmentExpeMatyCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DEPARTMENT_EXPE_MATY>();
        }

        private BridgeDAO<HIS_DEPARTMENT_EXPE_MATY> bridgeDAO;

        public bool Create(HIS_DEPARTMENT_EXPE_MATY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
