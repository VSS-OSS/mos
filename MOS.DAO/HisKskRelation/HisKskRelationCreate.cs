using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisKskRelation
{
    partial class HisKskRelationCreate : EntityBase
    {
        public HisKskRelationCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_RELATION>();
        }

        private BridgeDAO<HIS_KSK_RELATION> bridgeDAO;

        public bool Create(HIS_KSK_RELATION data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_KSK_RELATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
