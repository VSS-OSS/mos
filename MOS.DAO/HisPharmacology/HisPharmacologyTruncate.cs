using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPharmacology
{
    partial class HisPharmacologyTruncate : EntityBase
    {
        public HisPharmacologyTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PHARMACOLOGY>();
        }

        private BridgeDAO<HIS_PHARMACOLOGY> bridgeDAO;

        public bool Truncate(HIS_PHARMACOLOGY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_PHARMACOLOGY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
