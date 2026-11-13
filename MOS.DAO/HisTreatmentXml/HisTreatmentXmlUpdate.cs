using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTreatmentXml
{
    partial class HisTreatmentXmlUpdate : EntityBase
    {
        public HisTreatmentXmlUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_XML>();
        }

        private BridgeDAO<HIS_TREATMENT_XML> bridgeDAO;

        public bool Update(HIS_TREATMENT_XML data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_TREATMENT_XML> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
