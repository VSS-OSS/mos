using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPharmacology
{
    partial class HisPharmacologyUpdate : EntityBase
    {
        public HisPharmacologyUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PHARMACOLOGY>();
        }

        private BridgeDAO<HIS_PHARMACOLOGY> bridgeDAO;

        public bool Update(HIS_PHARMACOLOGY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_PHARMACOLOGY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
