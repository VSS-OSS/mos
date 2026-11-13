using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTreatmentXml
{
    partial class HisTreatmentXmlCheck : EntityBase
    {
        public HisTreatmentXmlCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_XML>();
        }

        private BridgeDAO<HIS_TREATMENT_XML> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
