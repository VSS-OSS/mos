using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisHealthVaccination
{
    partial class HisHealthVaccinationCreate : EntityBase
    {
        public HisHealthVaccinationCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEALTH_VACCINATION>();
        }

        private BridgeDAO<HIS_HEALTH_VACCINATION> bridgeDAO;

        public bool Create(HIS_HEALTH_VACCINATION data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
