using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCareerTitle
{
    partial class HisCareerTitleTruncate : EntityBase
    {
        public HisCareerTitleTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CAREER_TITLE>();
        }

        private BridgeDAO<HIS_CAREER_TITLE> bridgeDAO;

        public bool Truncate(HIS_CAREER_TITLE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_CAREER_TITLE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
