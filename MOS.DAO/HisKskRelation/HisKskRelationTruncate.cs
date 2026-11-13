using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskRelation
{
    partial class HisKskRelationTruncate : EntityBase
    {
        public HisKskRelationTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_RELATION>();
        }

        private BridgeDAO<HIS_KSK_RELATION> bridgeDAO;

        public bool Truncate(HIS_KSK_RELATION data)
        {
            return IsNotNull(data) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_KSK_RELATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
