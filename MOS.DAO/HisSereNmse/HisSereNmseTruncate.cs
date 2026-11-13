using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereNmse
{
    partial class HisSereNmseTruncate : EntityBase
    {
        public HisSereNmseTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_NMSE>();
        }

        private BridgeDAO<HIS_SERE_NMSE> bridgeDAO;

        public bool Truncate(HIS_SERE_NMSE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERE_NMSE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
