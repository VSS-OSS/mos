using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereServViex
{
    partial class HisSereServViexTruncate : EntityBase
    {
        public HisSereServViexTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_VIEX>();
        }

        private BridgeDAO<HIS_SERE_SERV_VIEX> bridgeDAO;

        public bool Truncate(HIS_SERE_SERV_VIEX data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERE_SERV_VIEX> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
