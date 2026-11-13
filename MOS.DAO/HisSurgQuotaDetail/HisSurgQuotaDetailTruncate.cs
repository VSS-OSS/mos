using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailTruncate : EntityBase
    {
        public HisSurgQuotaDetailTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA_DETAIL>();
        }

        private BridgeDAO<HIS_SURG_QUOTA_DETAIL> bridgeDAO;

        public bool Truncate(HIS_SURG_QUOTA_DETAIL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SURG_QUOTA_DETAIL> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
