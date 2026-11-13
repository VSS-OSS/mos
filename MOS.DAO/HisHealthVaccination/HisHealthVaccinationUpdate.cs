using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisHealthVaccination
{
    partial class HisHealthVaccinationUpdate : EntityBase
    {
        public HisHealthVaccinationUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEALTH_VACCINATION>();
        }

        private BridgeDAO<HIS_HEALTH_VACCINATION> bridgeDAO;

        public bool Update(HIS_HEALTH_VACCINATION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
