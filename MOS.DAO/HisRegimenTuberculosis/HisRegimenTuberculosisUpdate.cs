using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisUpdate : EntityBase
    {
        public HisRegimenTuberculosisUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TUBERCULOSIS>();
        }

        private BridgeDAO<HIS_REGIMEN_TUBERCULOSIS> bridgeDAO;

        public bool Update(HIS_REGIMEN_TUBERCULOSIS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_REGIMEN_TUBERCULOSIS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
