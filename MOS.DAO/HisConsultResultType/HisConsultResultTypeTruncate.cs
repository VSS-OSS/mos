using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisConsultResultType
{
    partial class HisConsultResultTypeTruncate : EntityBase
    {
        public HisConsultResultTypeTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_RESULT_TYPE>();
        }

        private BridgeDAO<HIS_CONSULT_RESULT_TYPE> bridgeDAO;

        public bool Truncate(HIS_CONSULT_RESULT_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_CONSULT_RESULT_TYPE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
