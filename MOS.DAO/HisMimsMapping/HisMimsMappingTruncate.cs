using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsMapping
{
    partial class HisMimsMappingTruncate : EntityBase
    {
        public HisMimsMappingTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_MAPPING>();
        }

        private BridgeDAO<HIS_MIMS_MAPPING> bridgeDAO;

        public bool Truncate(HIS_MIMS_MAPPING data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_MIMS_MAPPING> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
