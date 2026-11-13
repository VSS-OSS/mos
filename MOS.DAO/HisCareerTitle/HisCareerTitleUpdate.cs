using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCareerTitle
{
    partial class HisCareerTitleUpdate : EntityBase
    {
        public HisCareerTitleUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CAREER_TITLE>();
        }

        private BridgeDAO<HIS_CAREER_TITLE> bridgeDAO;

        public bool Update(HIS_CAREER_TITLE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CAREER_TITLE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
