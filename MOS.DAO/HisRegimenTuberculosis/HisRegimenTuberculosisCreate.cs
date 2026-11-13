using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisCreate : EntityBase
    {
        public HisRegimenTuberculosisCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TUBERCULOSIS>();
        }

        private BridgeDAO<HIS_REGIMEN_TUBERCULOSIS> bridgeDAO;

        public bool Create(HIS_REGIMEN_TUBERCULOSIS data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_REGIMEN_TUBERCULOSIS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
