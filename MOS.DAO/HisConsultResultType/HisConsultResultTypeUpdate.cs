using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisConsultResultType
{
    partial class HisConsultResultTypeUpdate : EntityBase
    {
        public HisConsultResultTypeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_RESULT_TYPE>();
        }

        private BridgeDAO<HIS_CONSULT_RESULT_TYPE> bridgeDAO;

        public bool Update(HIS_CONSULT_RESULT_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CONSULT_RESULT_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
