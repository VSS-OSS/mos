using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskRelation
{
    partial class HisKskRelationUpdate : EntityBase
    {
        public HisKskRelationUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_RELATION>();
        }

        private BridgeDAO<HIS_KSK_RELATION> bridgeDAO;

        public bool Update(HIS_KSK_RELATION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_RELATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
