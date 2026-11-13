using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentXml
{
    partial class HisTreatmentXmlCreate : EntityBase
    {
        public HisTreatmentXmlCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_XML>();
        }

        private BridgeDAO<HIS_TREATMENT_XML> bridgeDAO;

        public bool Create(HIS_TREATMENT_XML data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TREATMENT_XML> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
