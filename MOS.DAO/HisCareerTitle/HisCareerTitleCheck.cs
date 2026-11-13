using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisCareerTitle
{
    partial class HisCareerTitleCheck : EntityBase
    {
        public HisCareerTitleCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CAREER_TITLE>();
        }

        private BridgeDAO<HIS_CAREER_TITLE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
