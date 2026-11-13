using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedCreate : EntityBase
    {
        public HisExpMedimateUsedCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_EXP_MEDIMATE_USED>();
        }

        private BridgeDAO<HIS_EXP_MEDIMATE_USED> bridgeDAO;

        public bool Create(HIS_EXP_MEDIMATE_USED data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_EXP_MEDIMATE_USED> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
