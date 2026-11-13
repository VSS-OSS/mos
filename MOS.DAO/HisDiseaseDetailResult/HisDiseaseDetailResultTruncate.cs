using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultTruncate : EntityBase
    {
        public HisDiseaseDetailResultTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL_RESULT>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL_RESULT> bridgeDAO;

        public bool Truncate(HIS_DISEASE_DETAIL_RESULT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
