using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetail
{
    partial class HisDiseaseDetailTruncate : EntityBase
    {
        public HisDiseaseDetailTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL> bridgeDAO;

        public bool Truncate(HIS_DISEASE_DETAIL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_DISEASE_DETAIL> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
