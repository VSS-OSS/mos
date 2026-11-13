using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisHealthVaccination
{
    partial class HisHealthVaccinationTruncate : EntityBase
    {
        public HisHealthVaccinationTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEALTH_VACCINATION>();
        }

        private BridgeDAO<HIS_HEALTH_VACCINATION> bridgeDAO;

        public bool Truncate(HIS_HEALTH_VACCINATION data)
        {
            return IsNotNull(data) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
