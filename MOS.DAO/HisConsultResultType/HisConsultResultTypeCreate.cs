using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultResultType
{
    partial class HisConsultResultTypeCreate : EntityBase
    {
        public HisConsultResultTypeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_RESULT_TYPE>();
        }

        private BridgeDAO<HIS_CONSULT_RESULT_TYPE> bridgeDAO;

        public bool Create(HIS_CONSULT_RESULT_TYPE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CONSULT_RESULT_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
