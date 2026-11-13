using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultUpdate : EntityBase
    {
        public HisDiseaseDetailResultUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL_RESULT>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL_RESULT> bridgeDAO;

        public bool Update(HIS_DISEASE_DETAIL_RESULT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
