using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisCareerTitle
{
    partial class HisCareerTitleCreate : EntityBase
    {
        public HisCareerTitleCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CAREER_TITLE>();
        }

        private BridgeDAO<HIS_CAREER_TITLE> bridgeDAO;

        public bool Create(HIS_CAREER_TITLE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CAREER_TITLE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
