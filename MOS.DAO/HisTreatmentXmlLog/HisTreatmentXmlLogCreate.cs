using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentXmlLog
{
    partial class HisTreatmentXmlLogCreate : EntityBase
    {
        public HisTreatmentXmlLogCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_XML_LOG>();
        }

        private BridgeDAO<HIS_TREATMENT_XML_LOG> bridgeDAO;

        public bool Create(HIS_TREATMENT_XML_LOG data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TREATMENT_XML_LOG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
