using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisOverdoseReason
{
    partial class HisOverdoseReasonCreate : EntityBase
    {
        public HisOverdoseReasonCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_OVERDOSE_REASON>();
        }

        private BridgeDAO<HIS_OVERDOSE_REASON> bridgeDAO;

        public bool Create(HIS_OVERDOSE_REASON data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_OVERDOSE_REASON> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
