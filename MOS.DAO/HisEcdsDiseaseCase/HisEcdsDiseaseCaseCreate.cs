using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseCreate : EntityBase
    {
        public HisEcdsDiseaseCaseCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ECDS_DISEASE_CASE>();
        }

        private BridgeDAO<HIS_ECDS_DISEASE_CASE> bridgeDAO;

        public bool Create(HIS_ECDS_DISEASE_CASE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_ECDS_DISEASE_CASE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
